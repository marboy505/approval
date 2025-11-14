# syntax=docker/dockerfile:1

FROM eclipse-temurin:17.0.4_8-jdk-jammy

WORKDIR /app

# Files
COPY ./backend/mvnw ./backend/pom.xml ./


# Folders
COPY ./backend/.mvn/ .mvn
COPY ./backend/src ./src
COPY ./backend/pics ./pics

COPY ./protoc/bin/protoc /usr/bin/protoc
RUN protoc --version

RUN --mount=type=cache,target=/root/.m2 ./mvnw clean package spring-boot:repackage

# 2nd stage
FROM eclipse-temurin:17.0.4_8-jre-alpine
RUN apk add --no-cache tzdata
ENV TZ=Asia/Jakarta

WORKDIR /app
COPY --from=0 /app/target/meeting-0.0.1-SNAPSHOT.jar meeting-0.0.1-SNAPSHOT.jar

# Firebase files
COPY ./backend/coherent-lock-161803-firebase-adminsdk-gfbu1-0a18b7da26.json ./ 
COPY ./backend/firebase1-302909-firebase-adminsdk-vqerq-cef97f86db.json ./
COPY ./backend/test-dbdd7-firebase-adminsdk-5hpey-bd5d73a9cb.json ./
COPY ./backend/pics ./pics


CMD ["/bin/sh", "-c", "java -Xms8g -Xmx48g -XX:+UseG1GC -XX:+TieredCompilation -XX:+FlightRecorder -jar meeting-0.0.1-SNAPSHOT.jar"]
# CMD ["java","-jar", "meeting-0.0.1-SNAPSHOT.jar"]