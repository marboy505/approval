using MatrixAuthority.API.Models;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace MatrixAuthority.API.Data
{
    /// <summary>
    /// Database Seeder untuk initial data
    /// Akan dijalankan otomatis saat startup
    /// </summary>
    public class DatabaseSeeder
    {
        private readonly ApplicationDbContext _context;

        public DatabaseSeeder(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task SeedAsync()
        {
            // Seed in order
            await SeedUsersAsync();
            await SeedRolesAsync();
            await SeedApprovalGroupsAsync();
            await SeedApplicationsAsync();
            await SeedTransactionTypesAsync();
            await SeedApprovalTemplatesAsync();
            await SeedWorkflowRulesAsync();
            await SeedApprovalRequestsAsync();

            await _context.SaveChangesAsync();
        }

        private async Task SeedUsersAsync()
        {
            if (!await _context.Users.AnyAsync())
            {
                var users = new List<User>
                {
                    // Admin user (for login: admin/admin123)
                    new User
                    {
                        Username = "admin",
                        Email = "admin@matrix-authority.com",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
                        FullName = "System Administrator",
                        Position = "System Administrator",
                        Department = "IT",
                        IsActive = true,
                        ManagerId = null,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    },
                    // CEO
                    new User
                    {
                        Username = "ceo",
                        Email = "ceo@company.com",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"),
                        FullName = "Robert Johnson",
                        Position = "Chief Executive Officer",
                        Department = "Executive",
                        IsActive = true,
                        ManagerId = null,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    },
                    // Finance Director
                    new User
                    {
                        Username = "fin_director",
                        Email = "fin.director@company.com",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"),
                        FullName = "Sarah Wilson",
                        Position = "Finance Director",
                        Department = "Finance",
                        IsActive = true,
                        ManagerId = null, // Will be set to CEO
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    },
                    // Finance Manager
                    new User
                    {
                        Username = "fin_manager",
                        Email = "fin.manager@company.com",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"),
                        FullName = "Michael Chen",
                        Position = "Finance Manager",
                        Department = "Finance",
                        IsActive = true,
                        ManagerId = null, // Will be set to Finance Director
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    },
                    // Finance Staff
                    new User
                    {
                        Username = "fin_staff",
                        Email = "fin.staff@company.com",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"),
                        FullName = "Emily Davis",
                        Position = "Finance Staff",
                        Department = "Finance",
                        IsActive = true,
                        ManagerId = null, // Will be set to Finance Manager
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    },
                    // IT Director
                    new User
                    {
                        Username = "it_director",
                        Email = "it.director@company.com",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"),
                        FullName = "David Martinez",
                        Position = "IT Director",
                        Department = "IT",
                        IsActive = true,
                        ManagerId = null, // Will be set to CEO
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    },
                    // IT Manager
                    new User
                    {
                        Username = "it_manager",
                        Email = "it.manager@company.com",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"),
                        FullName = "Jennifer Lee",
                        Position = "IT Manager",
                        Department = "IT",
                        IsActive = true,
                        ManagerId = null, // Will be set to IT Director
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    },
                    // Operations Director
                    new User
                    {
                        Username = "ops_director",
                        Email = "ops.director@company.com",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"),
                        FullName = "James Anderson",
                        Position = "Operations Director",
                        Department = "Operations",
                        IsActive = true,
                        ManagerId = null, // Will be set to CEO
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    },
                    // Operations Manager
                    new User
                    {
                        Username = "ops_manager",
                        Email = "ops.manager@company.com",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"),
                        FullName = "Lisa Brown",
                        Position = "Operations Manager",
                        Department = "Operations",
                        IsActive = true,
                        ManagerId = null, // Will be set to Operations Director
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    },
                    // Operations Staff
                    new User
                    {
                        Username = "ops_staff",
                        Email = "ops.staff@company.com",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"),
                        FullName = "Kevin Taylor",
                        Position = "Operations Staff",
                        Department = "Operations",
                        IsActive = true,
                        ManagerId = null, // Will be set to Operations Manager
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    },
                    // HR Manager
                    new User
                    {
                        Username = "hr_manager",
                        Email = "hr.manager@company.com",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"),
                        FullName = "Patricia Moore",
                        Position = "HR Manager",
                        Department = "HR",
                        IsActive = true,
                        ManagerId = null, // Will be set to CEO
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    },
                    // Purchasing Manager
                    new User
                    {
                        Username = "purchasing_mgr",
                        Email = "purchasing@company.com",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"),
                        FullName = "Thomas White",
                        Position = "Purchasing Manager",
                        Department = "Purchasing",
                        IsActive = true,
                        ManagerId = null, // Will be set to Operations Director
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    }
                };

                await _context.Users.AddRangeAsync(users);
                await _context.SaveChangesAsync();

                // Set up reporting hierarchy
                var ceo = await _context.Users.FirstAsync(u => u.Username == "ceo");
                var finDirector = await _context.Users.FirstAsync(u => u.Username == "fin_director");
                var finManager = await _context.Users.FirstAsync(u => u.Username == "fin_manager");
                var finStaff = await _context.Users.FirstAsync(u => u.Username == "fin_staff");
                var itDirector = await _context.Users.FirstAsync(u => u.Username == "it_director");
                var itManager = await _context.Users.FirstAsync(u => u.Username == "it_manager");
                var opsDirector = await _context.Users.FirstAsync(u => u.Username == "ops_director");
                var opsManager = await _context.Users.FirstAsync(u => u.Username == "ops_manager");
                var opsStaff = await _context.Users.FirstAsync(u => u.Username == "ops_staff");
                var hrManager = await _context.Users.FirstAsync(u => u.Username == "hr_manager");
                var purchasingMgr = await _context.Users.FirstAsync(u => u.Username == "purchasing_mgr");

                // Set managers
                finDirector.ManagerId = ceo.Id;
                itDirector.ManagerId = ceo.Id;
                opsDirector.ManagerId = ceo.Id;
                hrManager.ManagerId = ceo.Id;
                finManager.ManagerId = finDirector.Id;
                finStaff.ManagerId = finManager.Id;
                itManager.ManagerId = itDirector.Id;
                opsManager.ManagerId = opsDirector.Id;
                opsStaff.ManagerId = opsManager.Id;
                purchasingMgr.ManagerId = opsDirector.Id;

                await _context.SaveChangesAsync();

                Console.WriteLine("✅ Users seeded successfully (12 users)");
            }
        }

        private async Task SeedRolesAsync()
        {
            if (!await _context.Roles.AnyAsync())
            {
                var roles = new List<Role>
                {
                    new Role { RoleCode = "CEO", RoleName = "Chief Executive Officer", Description = "Company CEO", IsActive = true, CreatedAt = DateTime.UtcNow },
                    new Role { RoleCode = "DIRECTOR", RoleName = "Director", Description = "Department Director", IsActive = true, CreatedAt = DateTime.UtcNow },
                    new Role { RoleCode = "MANAGER", RoleName = "Manager", Description = "Department Manager", IsActive = true, CreatedAt = DateTime.UtcNow },
                    new Role { RoleCode = "FINANCE_DIRECTOR", RoleName = "Finance Director", Description = "Finance Department Director", IsActive = true, CreatedAt = DateTime.UtcNow },
                    new Role { RoleCode = "FINANCE_MANAGER", RoleName = "Finance Manager", Description = "Finance Department Manager", IsActive = true, CreatedAt = DateTime.UtcNow },
                    new Role { RoleCode = "FINANCE_STAFF", RoleName = "Finance Staff", Description = "Finance Department Staff", IsActive = true, CreatedAt = DateTime.UtcNow },
                    new Role { RoleCode = "IT_DIRECTOR", RoleName = "IT Director", Description = "IT Department Director", IsActive = true, CreatedAt = DateTime.UtcNow },
                    new Role { RoleCode = "IT_MANAGER", RoleName = "IT Manager", Description = "IT Department Manager", IsActive = true, CreatedAt = DateTime.UtcNow },
                    new Role { RoleCode = "OPS_DIRECTOR", RoleName = "Operations Director", Description = "Operations Department Director", IsActive = true, CreatedAt = DateTime.UtcNow },
                    new Role { RoleCode = "OPS_MANAGER", RoleName = "Operations Manager", Description = "Operations Department Manager", IsActive = true, CreatedAt = DateTime.UtcNow },
                    new Role { RoleCode = "PURCHASING_MANAGER", RoleName = "Purchasing Manager", Description = "Purchasing Manager", IsActive = true, CreatedAt = DateTime.UtcNow }
                };

                await _context.Roles.AddRangeAsync(roles);
                await _context.SaveChangesAsync();

                // Assign roles to users
                var userRoles = new List<UserRole>();

                var ceo = await _context.Users.FirstAsync(u => u.Username == "ceo");
                var ceoRole = await _context.Roles.FirstAsync(r => r.RoleCode == "CEO");
                userRoles.Add(new UserRole { UserId = ceo.Id, RoleId = ceoRole.Id, AssignedAt = DateTime.UtcNow });

                var finDirector = await _context.Users.FirstAsync(u => u.Username == "fin_director");
                var finDirRole = await _context.Roles.FirstAsync(r => r.RoleCode == "FINANCE_DIRECTOR");
                userRoles.Add(new UserRole { UserId = finDirector.Id, RoleId = finDirRole.Id, AssignedAt = DateTime.UtcNow });

                var finManager = await _context.Users.FirstAsync(u => u.Username == "fin_manager");
                var finMgrRole = await _context.Roles.FirstAsync(r => r.RoleCode == "FINANCE_MANAGER");
                userRoles.Add(new UserRole { UserId = finManager.Id, RoleId = finMgrRole.Id, AssignedAt = DateTime.UtcNow });

                var itDirector = await _context.Users.FirstAsync(u => u.Username == "it_director");
                var itDirRole = await _context.Roles.FirstAsync(r => r.RoleCode == "IT_DIRECTOR");
                userRoles.Add(new UserRole { UserId = itDirector.Id, RoleId = itDirRole.Id, AssignedAt = DateTime.UtcNow });

                var opsDirector = await _context.Users.FirstAsync(u => u.Username == "ops_director");
                var opsDirRole = await _context.Roles.FirstAsync(r => r.RoleCode == "OPS_DIRECTOR");
                userRoles.Add(new UserRole { UserId = opsDirector.Id, RoleId = opsDirRole.Id, AssignedAt = DateTime.UtcNow });

                await _context.UserRoles.AddRangeAsync(userRoles);
                await _context.SaveChangesAsync();

                Console.WriteLine("✅ Roles seeded successfully (11 roles)");
            }
        }

        private async Task SeedApprovalGroupsAsync()
        {
            if (!await _context.ApprovalGroups.AnyAsync())
            {
                var groups = new List<ApprovalGroup>
                {
                    new ApprovalGroup { GroupCode = "EXEC_COMMITTEE", GroupName = "Executive Committee", Description = "Executive management committee", IsActive = true, CreatedAt = DateTime.UtcNow },
                    new ApprovalGroup { GroupCode = "BUDGET_COMMITTEE", GroupName = "Budget Committee", Description = "Budget approval committee", IsActive = true, CreatedAt = DateTime.UtcNow },
                    new ApprovalGroup { GroupCode = "IT_COMMITTEE", GroupName = "IT Steering Committee", Description = "IT projects and purchases committee", IsActive = true, CreatedAt = DateTime.UtcNow },
                    new ApprovalGroup { GroupCode = "FINANCE_TEAM", GroupName = "Finance Team", Description = "Finance department team", IsActive = true, CreatedAt = DateTime.UtcNow },
                    new ApprovalGroup { GroupCode = "PROCUREMENT_TEAM", GroupName = "Procurement Team", Description = "Procurement team", IsActive = true, CreatedAt = DateTime.UtcNow }
                };

                await _context.ApprovalGroups.AddRangeAsync(groups);
                await _context.SaveChangesAsync();

                // Assign users to groups
                var ceo = await _context.Users.FirstAsync(u => u.Username == "ceo");
                var finDirector = await _context.Users.FirstAsync(u => u.Username == "fin_director");
                var finManager = await _context.Users.FirstAsync(u => u.Username == "fin_manager");
                var itDirector = await _context.Users.FirstAsync(u => u.Username == "it_director");
                var opsDirector = await _context.Users.FirstAsync(u => u.Username == "ops_director");
                var purchasingMgr = await _context.Users.FirstAsync(u => u.Username == "purchasing_mgr");

                var execComm = await _context.ApprovalGroups.FirstAsync(g => g.GroupCode == "EXEC_COMMITTEE");
                var budgetComm = await _context.ApprovalGroups.FirstAsync(g => g.GroupCode == "BUDGET_COMMITTEE");
                var itComm = await _context.ApprovalGroups.FirstAsync(g => g.GroupCode == "IT_COMMITTEE");
                var finTeam = await _context.ApprovalGroups.FirstAsync(g => g.GroupCode == "FINANCE_TEAM");
                var procTeam = await _context.ApprovalGroups.FirstAsync(g => g.GroupCode == "PROCUREMENT_TEAM");

                var groupMembers = new List<GroupMember>
                {
                    new GroupMember { GroupId = execComm.Id, UserId = ceo.Id, JoinedAt = DateTime.UtcNow },
                    new GroupMember { GroupId = execComm.Id, UserId = finDirector.Id, JoinedAt = DateTime.UtcNow },
                    new GroupMember { GroupId = execComm.Id, UserId = itDirector.Id, JoinedAt = DateTime.UtcNow },
                    new GroupMember { GroupId = budgetComm.Id, UserId = ceo.Id, JoinedAt = DateTime.UtcNow },
                    new GroupMember { GroupId = budgetComm.Id, UserId = finDirector.Id, JoinedAt = DateTime.UtcNow },
                    new GroupMember { GroupId = itComm.Id, UserId = itDirector.Id, JoinedAt = DateTime.UtcNow },
                    new GroupMember { GroupId = finTeam.Id, UserId = finDirector.Id, JoinedAt = DateTime.UtcNow },
                    new GroupMember { GroupId = finTeam.Id, UserId = finManager.Id, JoinedAt = DateTime.UtcNow },
                    new GroupMember { GroupId = procTeam.Id, UserId = purchasingMgr.Id, JoinedAt = DateTime.UtcNow },
                    new GroupMember { GroupId = procTeam.Id, UserId = opsDirector.Id, JoinedAt = DateTime.UtcNow }
                };

                await _context.GroupMembers.AddRangeAsync(groupMembers);
                await _context.SaveChangesAsync();

                Console.WriteLine("✅ Approval Groups seeded successfully (5 groups)");
            }
        }

        private async Task SeedApplicationsAsync()
        {
            if (!await _context.Applications.AnyAsync())
            {
                var applications = new List<Application>
                {
                    new Application { Name = "Purchase Order System", Description = "Purchase order management system", WebhookUrl = "http://localhost:5100/webhook/po", IsActive = true, CreatedAt = DateTime.UtcNow },
                    new Application { Name = "Invoice System", Description = "Invoice approval system", WebhookUrl = "http://localhost:5100/webhook/invoice", IsActive = true, CreatedAt = DateTime.UtcNow },
                    new Application { Name = "Budget Request System", Description = "Budget allocation request system", WebhookUrl = "http://localhost:5100/webhook/budget", IsActive = true, CreatedAt = DateTime.UtcNow },
                    new Application { Name = "Leave Management", Description = "Employee leave request system", WebhookUrl = "http://localhost:5100/webhook/leave", IsActive = true, CreatedAt = DateTime.UtcNow },
                    new Application { Name = "Asset Procurement", Description = "Asset and equipment procurement", WebhookUrl = "http://localhost:5100/webhook/asset", IsActive = true, CreatedAt = DateTime.UtcNow }
                };

                await _context.Applications.AddRangeAsync(applications);
                await _context.SaveChangesAsync();

                Console.WriteLine("✅ Applications seeded successfully (5 applications)");
            }
        }

        private async Task SeedTransactionTypesAsync()
        {
            if (!await _context.TransactionTypes.AnyAsync())
            {
                var poApp = await _context.Applications.FirstOrDefaultAsync(a => a.Name == "Purchase Order System");
                var invoiceApp = await _context.Applications.FirstOrDefaultAsync(a => a.Name == "Invoice System");
                var budgetApp = await _context.Applications.FirstOrDefaultAsync(a => a.Name == "Budget Request System");
                var leaveApp = await _context.Applications.FirstOrDefaultAsync(a => a.Name == "Leave Management");
                var assetApp = await _context.Applications.FirstOrDefaultAsync(a => a.Name == "Asset Procurement");

                if (poApp == null || invoiceApp == null || budgetApp == null || leaveApp == null || assetApp == null)
                {
                    Console.WriteLine("❌ Required applications not found for seeding transaction types.");
                    return;
                }

                var transactionTypes = new List<TransactionType>
                {
                    new TransactionType { TypeCode = "PURCHASE_REQUISITION", TypeName = "Purchase Requisition", Description = "Purchase order request", ApplicationId = poApp.Id, IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                    new TransactionType { TypeCode = "PO_ABOVE_10000", TypeName = "PO Above 10,000", Description = "Purchase order above 10,000", ApplicationId = poApp.Id, IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                    new TransactionType { TypeCode = "PO_ABOVE_50000", TypeName = "PO Above 50,000", Description = "Purchase order above 50,000", ApplicationId = poApp.Id, IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                    new TransactionType { TypeCode = "INVOICE_PAYMENT", TypeName = "Invoice Payment", Description = "Supplier invoice payment", ApplicationId = invoiceApp.Id, IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                    new TransactionType { TypeCode = "BUDGET_REQUEST", TypeName = "Budget Request", Description = "Budget allocation request", ApplicationId = budgetApp.Id, IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                    new TransactionType { TypeCode = "BUDGET_ABOVE_50000", TypeName = "Budget Above 50,000", Description = "Budget request above 50,000", ApplicationId = budgetApp.Id, IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                    new TransactionType { TypeCode = "LEAVE_REQUEST", TypeName = "Leave Request", Description = "Employee leave request", ApplicationId = leaveApp.Id, IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                    new TransactionType { TypeCode = "ASSET_PURCHASE", TypeName = "Asset Purchase", Description = "Asset and equipment purchase", ApplicationId = assetApp.Id, IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                    new TransactionType { TypeCode = "IT_EQUIPMENT", TypeName = "IT Equipment", Description = "IT equipment and software", ApplicationId = assetApp.Id, IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
                };

                await _context.TransactionTypes.AddRangeAsync(transactionTypes);
                await _context.SaveChangesAsync();

                Console.WriteLine("✅ Transaction Types seeded successfully (9 transaction types)");
            }
        }

        private async Task SeedApprovalTemplatesAsync()
        {
            if (!await _context.ApprovalTemplates.AnyAsync())
            {
                var poApp = await _context.Applications.FirstOrDefaultAsync(a => a.Name == "Purchase Order System");
                var invoiceApp = await _context.Applications.FirstOrDefaultAsync(a => a.Name == "Invoice System");
                var budgetApp = await _context.Applications.FirstOrDefaultAsync(a => a.Name == "Budget Request System");
                var admin = await _context.Users.FirstOrDefaultAsync(u => u.Username == "admin");
                var finDirector = await _context.Users.FirstOrDefaultAsync(u => u.Username == "fin_director");
                var ceo = await _context.Users.FirstOrDefaultAsync(u => u.Username == "ceo");

                // Periksa apakah semua data yang dibutuhkan sudah ada
                if (poApp == null || invoiceApp == null || budgetApp == null || admin == null || finDirector == null || ceo == null)
                {
                    Console.WriteLine("❌ Required data not found for seeding templates. Ensure Applications and Users are seeded first.");
                    return;
                }

                var templates = new List<ApprovalTemplate>
                {
                    // PO Template with SUPERVISORY -> ROLE -> USER
                    new ApprovalTemplate
                    {
                        Name = "Standard Purchase Order",
                        Description = "Standard PO approval: Manager -> Finance Director -> CEO",
                        CreatedById = admin.Id,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    },
                    // Invoice Template with SUPERVISORY -> GROUP
                    new ApprovalTemplate
                    {
                        Name = "Invoice Approval",
                        Description = "Invoice approval: Manager -> Finance Team",
                        CreatedById = admin.Id,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    },
                    // Budget with all 4 types
                    new ApprovalTemplate
                    {
                        Name = "Large Budget Request",
                        Description = "Budget approval: Manager -> Finance Role -> Budget Committee -> CEO",
                        CreatedById = admin.Id,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    }
                };

                await _context.ApprovalTemplates.AddRangeAsync(templates);
                await _context.SaveChangesAsync();

                // Add steps for each template
                var poTemplate = await _context.ApprovalTemplates.FirstOrDefaultAsync(t => t.Name == "Standard Purchase Order");
                var finDirRole = await _context.Roles.FirstOrDefaultAsync(r => r.RoleCode == "FINANCE_DIRECTOR");

                if (poTemplate != null && finDirRole != null)
                {
                    var poSteps = new List<ApprovalTemplateStep>
                    {
                        new ApprovalTemplateStep { TemplateId = poTemplate.Id, StepNumber = 1, ApproverRole = "SUPERVISORY", Required = true, IsParallel = false },
                        new ApprovalTemplateStep { TemplateId = poTemplate.Id, StepNumber = 2, ApproverRole = "ROLE", Required = true, IsParallel = false },
                        new ApprovalTemplateStep { TemplateId = poTemplate.Id, StepNumber = 3, ApproverRole = "USER", ApproverUserId = ceo.Id, Required = true, IsParallel = false }
                    };

                    await _context.ApprovalTemplateSteps.AddRangeAsync(poSteps);
                }

                var invoiceTemplate = await _context.ApprovalTemplates.FirstOrDefaultAsync(t => t.Name == "Invoice Approval");
                var finTeam = await _context.ApprovalGroups.FirstOrDefaultAsync(g => g.GroupCode == "FINANCE_TEAM");

                if (invoiceTemplate != null && finTeam != null)
                {
                    var invoiceSteps = new List<ApprovalTemplateStep>
                    {
                        new ApprovalTemplateStep { TemplateId = invoiceTemplate.Id, StepNumber = 1, ApproverRole = "SUPERVISORY", Required = true, IsParallel = false },
                        new ApprovalTemplateStep { TemplateId = invoiceTemplate.Id, StepNumber = 2, ApproverRole = "GROUP", Required = true, IsParallel = false }
                    };

                    await _context.ApprovalTemplateSteps.AddRangeAsync(invoiceSteps);
                }

                var budgetTemplate = await _context.ApprovalTemplates.FirstOrDefaultAsync(t => t.Name == "Large Budget Request");
                var budgetComm = await _context.ApprovalGroups.FirstOrDefaultAsync(g => g.GroupCode == "BUDGET_COMMITTEE");

                if (budgetTemplate != null && budgetComm != null)
                {
                    var budgetSteps = new List<ApprovalTemplateStep>
                    {
                        new ApprovalTemplateStep { TemplateId = budgetTemplate.Id, StepNumber = 1, ApproverRole = "SUPERVISORY", Required = true, IsParallel = false },
                        new ApprovalTemplateStep { TemplateId = budgetTemplate.Id, StepNumber = 2, ApproverRole = "ROLE", Required = true, IsParallel = false },
                        new ApprovalTemplateStep { TemplateId = budgetTemplate.Id, StepNumber = 3, ApproverRole = "GROUP", Required = true, IsParallel = false },
                        new ApprovalTemplateStep { TemplateId = budgetTemplate.Id, StepNumber = 4, ApproverRole = "USER", ApproverUserId = ceo.Id, Required = true, IsParallel = false }
                    };

                    await _context.ApprovalTemplateSteps.AddRangeAsync(budgetSteps);
                }

                await _context.SaveChangesAsync();

                Console.WriteLine("✅ Approval Templates seeded successfully (3 templates with steps)");
            }
        }

        private async Task SeedWorkflowRulesAsync()
        {
            if (!await _context.WorkflowRules.AnyAsync())
            {
                var poApp = await _context.Applications.FirstOrDefaultAsync(a => a.Name == "Purchase Order System");
                var poTemplate = await _context.ApprovalTemplates.FirstOrDefaultAsync(t => t.Name == "Standard Purchase Order");
                var budgetApp = await _context.Applications.FirstOrDefaultAsync(a => a.Name == "Budget Request System");
                var budgetTemplate = await _context.ApprovalTemplates.FirstOrDefaultAsync(t => t.Name == "Large Budget Request");

                // Pastikan semua data yang diperlukan tersedia
                if (poApp == null || poTemplate == null || budgetApp == null || budgetTemplate == null)
                {
                    Console.WriteLine("❌ Required data not found for seeding workflow rules. Ensure Applications and Templates are seeded first.");
                    return;
                }

                var rules = new List<WorkflowRule>
                {
                    new WorkflowRule
                    {
                        TransactionType = "PO_ABOVE_10000",
                        ApplicationId = poApp.Id,
                        Priority = 1,
                        Conditions = "{\"field\":\"amount\",\"operator\":\">\",\"value\":10000}",
                        ActionType = "REQUIRE_APPROVAL_BY",
                        ActionDetails = "{\"type\":\"SUPERVISORY\",\"levels\":1}",
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    },
                    new WorkflowRule
                    {
                        TransactionType = "BUDGET_ABOVE_50000",
                        ApplicationId = budgetApp.Id,
                        Priority = 1,
                        Conditions = "{\"field\":\"amount\",\"operator\":\">\",\"value\":50000}",
                        ActionType = "REQUIRE_APPROVAL_BY",
                        ActionDetails = "{\"type\":\"GROUP\",\"groupCode\":\"BUDGET_COMMITTEE\"}",
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    }
                };

                await _context.WorkflowRules.AddRangeAsync(rules);
                await _context.SaveChangesAsync();

                Console.WriteLine("✅ Workflow Rules seeded successfully (2 rules)");
            }
        }

        private async Task SeedApprovalRequestsAsync()
        {
            if (!await _context.ApprovalRequests.AnyAsync())
            {
                var poApp = await _context.Applications.FirstOrDefaultAsync(a => a.Name == "Purchase Order System");
                var invoiceApp = await _context.Applications.FirstOrDefaultAsync(a => a.Name == "Invoice System");
                var budgetApp = await _context.Applications.FirstOrDefaultAsync(a => a.Name == "Budget Request System");
                var poTemplate = await _context.ApprovalTemplates.FirstOrDefaultAsync(t => t.Name == "Standard Purchase Order");
                var invoiceTemplate = await _context.ApprovalTemplates.FirstOrDefaultAsync(t => t.Name == "Invoice Approval");
                var budgetTemplate = await _context.ApprovalTemplates.FirstOrDefaultAsync(t => t.Name == "Large Budget Request");

                var opsStaff = await _context.Users.FirstOrDefaultAsync(u => u.Username == "ops_staff");
                var finStaff = await _context.Users.FirstOrDefaultAsync(u => u.Username == "fin_staff");
                var opsManager = await _context.Users.FirstOrDefaultAsync(u => u.Username == "ops_manager");
                var finManager = await _context.Users.FirstOrDefaultAsync(u => u.Username == "fin_manager");
                var finDirector = await _context.Users.FirstOrDefaultAsync(u => u.Username == "fin_director");
                var ceo = await _context.Users.FirstOrDefaultAsync(u => u.Username == "ceo");

                // Pastikan semua data yang diperlukan tersedia
                if (poApp == null || invoiceApp == null || budgetApp == null || poTemplate == null || 
                    invoiceTemplate == null || budgetTemplate == null || opsStaff == null || 
                    finStaff == null || opsManager == null || finManager == null || 
                    finDirector == null || ceo == null)
                {
                    Console.WriteLine("❌ Required data not found for seeding approval requests. Ensure Applications, Templates, and Users are seeded first.");
                    return;
                }

                var requests = new List<ApprovalRequest>
                {
                    // Pending PO Request
                    new ApprovalRequest
                    {
                        RequestId = "PO-2025-001",
                        Title = "Office Equipment Purchase",
                        Description = "Purchase of 10 laptops and accessories",
                        Data = JsonSerializer.Serialize(new { amount = 15000, items = "10 Laptops, 10 Mice, 10 Bags", vendor = "Tech Supply Co" }),
                        Status = "pending",
                        CurrentStep = 1,
                        TotalSteps = 3,
                        ApplicationId = poApp.Id,
                        TemplateId = poTemplate.Id,
                        RequesterUserId = opsStaff.Id,
                        CreatedAt = DateTime.UtcNow.AddDays(-2),
                        UpdatedAt = DateTime.UtcNow.AddDays(-2)
                    },
                    // Approved Invoice
                    new ApprovalRequest
                    {
                        RequestId = "INV-2025-003",
                        Title = "Software License Invoice",
                        Description = "Annual software license renewal",
                        Data = JsonSerializer.Serialize(new { amount = 5000, vendor = "Microsoft", invoiceNo = "INV-MS-2025-003" }),
                        Status = "approved",
                        CurrentStep = 2,
                        TotalSteps = 2,
                        ApplicationId = invoiceApp.Id,
                        TemplateId = invoiceTemplate.Id,
                        RequesterUserId = finStaff.Id,
                        CreatedAt = DateTime.UtcNow.AddDays(-5),
                        UpdatedAt = DateTime.UtcNow.AddDays(-3)
                    },
                    // Pending Budget Request
                    new ApprovalRequest
                    {
                        RequestId = "BGT-2025-002",
                        Title = "Q2 Marketing Budget",
                        Description = "Marketing budget allocation for Q2 campaigns",
                        Data = JsonSerializer.Serialize(new { amount = 75000, quarter = "Q2", department = "Marketing", campaigns = 5 }),
                        Status = "pending",
                        CurrentStep = 2,
                        TotalSteps = 4,
                        ApplicationId = budgetApp.Id,
                        TemplateId = budgetTemplate.Id,
                        RequesterUserId = opsStaff.Id,
                        CreatedAt = DateTime.UtcNow.AddDays(-3),
                        UpdatedAt = DateTime.UtcNow.AddDays(-1)
                    },
                    // Rejected PO
                    new ApprovalRequest
                    {
                        RequestId = "PO-2025-002",
                        Title = "Luxury Office Furniture",
                        Description = "High-end executive furniture",
                        Data = JsonSerializer.Serialize(new { amount = 25000, items = "Executive desk, Chair, Cabinet", vendor = "Luxury Office" }),
                        Status = "rejected",
                        CurrentStep = 3,
                        TotalSteps = 3,
                        ApplicationId = poApp.Id,
                        TemplateId = poTemplate.Id,
                        RequesterUserId = opsStaff.Id,
                        CreatedAt = DateTime.UtcNow.AddDays(-7),
                        UpdatedAt = DateTime.UtcNow.AddDays(-5)
                    },
                    // Another Pending Invoice
                    new ApprovalRequest
                    {
                        RequestId = "INV-2025-004",
                        Title = "Cloud Services Invoice",
                        Description = "Monthly AWS cloud services",
                        Data = JsonSerializer.Serialize(new { amount = 3500, vendor = "Amazon AWS", invoiceNo = "AWS-2025-001" }),
                        Status = "pending",
                        CurrentStep = 1,
                        TotalSteps = 2,
                        ApplicationId = invoiceApp.Id,
                        TemplateId = invoiceTemplate.Id,
                        RequesterUserId = finStaff.Id,
                        CreatedAt = DateTime.UtcNow.AddDays(-1),
                        UpdatedAt = DateTime.UtcNow.AddDays(-1)
                    }
                };

                await _context.ApprovalRequests.AddRangeAsync(requests);
                await _context.SaveChangesAsync();

                // Create approval step instances for each request
                var poRequest1 = await _context.ApprovalRequests.FirstAsync(r => r.RequestId == "PO-2025-001");
                var poSteps = await _context.ApprovalTemplateSteps.Where(s => s.TemplateId == poTemplate.Id).OrderBy(s => s.StepNumber).ToListAsync();

                var po1StepInstances = new List<ApprovalStepInstance>
                {
                    // Step 1: Operations Manager
                    new ApprovalStepInstance
                    {
                        RequestId = poRequest1.Id,
                        StepNumber = 1,
                        ApproverRole = "SUPERVISORY",
                        ApproverUserId = opsManager.Id,
                        Status = "pending",
                        Required = true,
                        IsParallel = false,
                        CreatedAt = DateTime.UtcNow.AddDays(-2),
                        UpdatedAt = DateTime.UtcNow.AddDays(-2)
                    },
                    // Step 2: Finance Director
                    new ApprovalStepInstance
                    {
                        RequestId = poRequest1.Id,
                        StepNumber = 2,
                        ApproverRole = "FINANCE_DIRECTOR",
                        ApproverUserId = finDirector.Id,
                        Status = "waiting",
                        Required = true,
                        IsParallel = false,
                        CreatedAt = DateTime.UtcNow.AddDays(-2),
                        UpdatedAt = DateTime.UtcNow.AddDays(-2)
                    },
                    // Step 3: CEO
                    new ApprovalStepInstance
                    {
                        RequestId = poRequest1.Id,
                        StepNumber = 3,
                        ApproverRole = "CEO",
                        ApproverUserId = ceo.Id,
                        Status = "waiting",
                        Required = true,
                        IsParallel = false,
                        CreatedAt = DateTime.UtcNow.AddDays(-2),
                        UpdatedAt = DateTime.UtcNow.AddDays(-2)
                    }
                };

                await _context.ApprovalStepInstances.AddRangeAsync(po1StepInstances);
                await _context.SaveChangesAsync();

                Console.WriteLine("✅ Approval Requests seeded successfully (5 requests with steps)");
            }
        }
    }
}
