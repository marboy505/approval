#!/usr/bin/python3

from argparse import ArgumentParser
import json
import pprint
import subprocess
import sys
import os

parser = ArgumentParser('Matrix Authority GSPE manager')

parser.add_argument(
    'action', help='Action: run | build')
parser.add_argument('type', help='Type: backend | frontend')
parser.add_argument('deploy', help='Environment: dev | prod | server-lokal')
parser.add_argument('--file_name', help='File name for build: 0.0.2.zip')

args = parser.parse_args()

# Check run type
if args.type != 'backend' and args.type != 'frontend':
    print(f'Type invalid: {args.type}')
    parser.print_usage()
    sys.exit(1)

# Check deploy type
if args.deploy != 'dev' and args.deploy != 'prod' and args.deploy != 'server-lokal':
    print(f'Deploy invalid: {args.deploy}')
    parser.print_usage()
    sys.exit(1)

# Backend template properties file
backend_template_properties_file = open(
    'application.template.properties', 'r+')
backend_template_properties_contents = backend_template_properties_file.read()
backend_template_properties_file.close()

# Frontend template file
frontend_template_properties_file = open(
    'frontend.template.env', 'r+')
frontend_template_properties_contents = frontend_template_properties_file.read()
frontend_template_properties_file.close()

# Load environment configuration
env_json_file = open('config.json', 'r+')
env_json_file_contents = env_json_file.read()
env_json_file.close()

env_json = json.loads(env_json_file_contents)

# Replace backend envs
for p in env_json[args.deploy]:
    backend_template_properties_contents = backend_template_properties_contents.replace(
        f'#{{{p}}}', env_json[args.deploy][p])

# Replace frontend envs
for p in env_json[args.deploy]:
    frontend_template_properties_contents = frontend_template_properties_contents.replace(
        f'#{{{p}}}', env_json[args.deploy][p])

print("Updated backend properties:")
print(backend_template_properties_contents)
print("\nUpdated frontend properties:")
print(frontend_template_properties_contents)

# Write to application.properties template for backend
backend_properties_path = './backend/MatrixAuthority.API/appsettings.json'
if os.path.exists(backend_properties_path):
    # Read the original appsettings
    with open(backend_properties_path, 'r') as f:
        import re
        content = f.read()
        
        # Replace placeholders with actual values
        for key, value in env_json[args.deploy].items():
            content = re.sub(r'#\{' + key + r'\}', str(value), content)

    # Write updated appsettings
    with open('./backend/MatrixAuthority.API/appsettings.json', 'w') as f:
        f.write(content)

# Write to frontend
frontend_env_path = './frontend/.env'
with open(frontend_env_path, 'w') as f:
    f.write(frontend_template_properties_contents)

steps = []

if args.type == 'frontend':
    if args.action == 'run':
        if args.deploy == 'dev':
            steps = [
                ('npm install', './frontend'),
                ('npm run serve', './frontend')
            ]
        elif args.deploy == 'server-lokal':
            steps = [
                ('npm install', './frontend'),
                ('npm run build', './frontend'),
                ('npx serve -s dist -l 3000', './frontend')
            ]
        else:  # prod
            steps = [
                ('npm install', './frontend'),
                ('npm run build', './frontend')
            ]

    elif args.action == 'build':
        steps = [
            ('npm install', './frontend'),
            ('npm run build', './frontend'),
            ('tar -czf frontend-release.tar.gz -C ./frontend/dist .', '.')
        ]

elif args.type == 'backend':
    if args.action == 'run':
        if args.deploy == 'dev':
            # For development, run using dotnet watch
            steps = [
                ('dotnet restore', './backend/MatrixAuthority.API'),
                ('dotnet watch run', './backend/MatrixAuthority.API')
            ]
        else:  # prod or server-lokal
            steps = [
                ('dotnet restore', './backend/MatrixAuthority.API'),
                ('dotnet run', './backend/MatrixAuthority.API')
            ]

    elif args.action == 'build':
        steps = [
            ('dotnet restore', './backend/MatrixAuthority.API'),
            ('dotnet publish -c Release -o ./publish', './backend/MatrixAuthority.API'),
            (f'docker build -t matrix-authority-backend .', './backend/MatrixAuthority.API'),
        ]

for (step, cwd) in steps:
    result = subprocess.run(step, shell=True, cwd=cwd)
    if result.returncode != 0:
        print(f"Error executing: {step} in {cwd}")
        sys.exit(result.returncode)