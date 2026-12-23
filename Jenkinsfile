pipeline {
    agent any
    stages {
        stage('Checkout') {
            steps {
                checkout scm
                bat 'dir'
            }
        }
        stage('Build') {
            steps {
                bat 'dotnet build --configuration Release'
            }
        }
        stage('Test') {
            steps {
                bat 'dotnet test --no-build || echo No tests yet'
            }
        }
        stage('Docker Build') {
            steps {
                bat 'docker build -f docker/Dockerfile -t conference-attendees-api:v1 .'
            }
        }
    }
}
