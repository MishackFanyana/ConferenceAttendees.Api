Conference Attendees API

I built this to learn how a real app works end to end - API, database, Docker and Kubernetes.

It's a small app to add, list and delete people attending a conference.

What it does

- Add an attendee from a form (name, email, company)
- List all attendees from MongoDB
- Delete an attendee
- Frontend is served from the same API, no separate frontend project

Stack I used

- C# / ASP.NET Core - Minimal APIs, I kept it in one `Program.cs` file to keep it simple
- MongoDB - stores the attendees
- Docker - multi-stage build, image is `my-k8s-app:v2`
- Kubernetes - running in Minikube, namespace `conference-app`
- Plain HTML + JS for the frontend

How to run it

Locally

```bash
dotnet run
Then open http://localhost:5000
With Dockerbashdocker build -f docker/Dockerfile -t my-k8s-app:v2 .
docker run -p 8081:80 my-k8s-app:v2With Kubernetes (Minikube)bashminikube start
kubectl apply -f k8s/
kubectl port-forward svc/my-k8s-app-service 8081:80 -n conference-appThen open http://localhost:8081/
API
GET / - the formGET /attendees - list allGET /attendees/{id} - get onePOST /attendees - create, body is {"name":"...","email":"...","company":"..."}DELETE /attendees/{id} - deleteWhat I struggled with
Mongo data kept going back to [] after restart. Fixed it with a PersistentVolumeClaim so the data stays.Port-forward kept failing with services "my-k8s-app" not found. My service is actually called my-k8s-app-service, not my-k8s-app.minikube image load was very slow on my laptop, had to just wait for it.At first I had the Mongo password hardcoded in Program.cs. Changed it to use env vars / config instead.TODO
Add update (PUT) and searchAdd validation for emailSplit Program.cs into controllers/services when it gets biggerjavascript
Steps:
1. In VS Code, open `README.md`
2. `Ctrl + A` to select all
3. `Ctrl + V` to paste this
4. `Ctrl + S` to save — blue dot must disappear

Then tell me "saved" and we'll do `git init`.