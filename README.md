# 📝 Todo API — ASP.NET Core + MongoDB + JWT

API REST sécurisée par rôles (Admin / User) avec authentification JWT, base de données MongoDB, et déploiement Docker.

---

## 📁 Structure du projet

```
TodoApi/
├── Controllers/
│   ├── AuthController.cs     # Login → génère un token JWT
│   └── TodoController.cs     # CRUD des todos (protégé par rôles)
├── Models/
│   ├── TodoItem.cs           # Modèle de données
│   └── MongoDbSettings.cs    # Config MongoDB
├── Services/
│   └── TodoService.cs        # Logique d'accès à MongoDB
├── Program.cs                # Configuration principale
├── appsettings.json          # Config MongoDB + JWT (Docker)
├── appsettings.Development.json  # Config pour développement local
├── TodoApi.csproj            # Dépendances NuGet
├── Dockerfile                # Image Docker de l'API
└── docker-compose.yml        # Lance l'API + MongoDB ensemble
```

---

## 🚀 Lancer avec Docker (recommandé)

### Prérequis
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) installé et lancé

### Commandes

```bash
# 1. Se placer dans le dossier du projet
cd TodoApi

# 2. Construire et démarrer les conteneurs (API + MongoDB)
docker-compose up --build

# 3. L'API est accessible sur :
#    http://localhost:8080  (Swagger UI s'ouvre directement)
```

Pour arrêter :
```bash
docker-compose down
```

Pour supprimer aussi les données MongoDB :
```bash
docker-compose down -v
```

---

## 💻 Lancer en local (Visual Studio / VS Code)

### Prérequis
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8)
- [MongoDB Community](https://www.mongodb.com/try/download/community) installé et lancé sur `localhost:27017`

### Commandes

```bash
# Restaurer les packages
dotnet restore

# Lancer l'application
dotnet run
```

L'API sera accessible sur `https://localhost:5001` ou `http://localhost:5000`.

> ⚠️ Le fichier `appsettings.Development.json` pointe automatiquement vers `localhost:27017`.

---

## 🔐 Comptes de test

| Utilisateur | Mot de passe | Rôle  | Droits                    |
|-------------|--------------|-------|---------------------------|
| `admin`     | `admin123`   | Admin | GET, POST, PUT, DELETE    |
| `usertest`  | `user123`    | User  | GET seulement             |

---

## 🧪 Guide de test — Swagger

### Étape 1 : Obtenir un token JWT

1. Ouvre **http://localhost:8080** dans ton navigateur (Swagger s'affiche)
2. Clique sur `POST /api/auth/login`
3. Clique sur **"Try it out"**
4. Entre l'un de ces corps JSON :

**Pour Admin :**
```json
{
  "username": "admin",
  "password": "admin123"
}
```

**Pour User :**
```json
{
  "username": "usertest",
  "password": "user123"
}
```

5. Clique **Execute** → copie le champ `"token"` dans la réponse

### Étape 2 : S'authentifier dans Swagger

1. Clique sur le bouton **"Authorize 🔒"** en haut à droite
2. Dans le champ, entre uniquement la valeur du token (sans le mot "Bearer") :
   ```
   eyJhbGciOiJIUzI1NiIs...
   ```
3. Clique **Authorize** → **Close**

### Étape 3 : Tester les endpoints

| Endpoint              | Admin | User |
|-----------------------|-------|------|
| GET /api/todo         | ✅    | ✅   |
| GET /api/todo/{id}    | ✅    | ✅   |
| POST /api/todo        | ✅    | ❌ 403|
| PUT /api/todo/{id}    | ✅    | ❌ 403|
| DELETE /api/todo/{id} | ✅    | ❌ 403|

---

## 🧪 Guide de test — Postman

### Étape 1 : Login (obtenir le token)

- **Méthode :** `POST`
- **URL :** `http://localhost:8080/api/auth/login`
- **Body → raw → JSON :**
```json
{
  "username": "admin",
  "password": "admin123"
}
```
- Copie la valeur de `"token"` dans la réponse

### Étape 2 : Utiliser le token

Dans chaque requête suivante :
- Onglet **Authorization**
- Type : **Bearer Token**
- Colle le token dans le champ **Token**

### Étape 3 : Créer un todo (Admin)

- **Méthode :** `POST`
- **URL :** `http://localhost:8080/api/todo`
- **Body → raw → JSON :**
```json
{
  "title": "Finir le projet",
  "description": "Rendre avant minuit",
  "isCompleted": false
}
```

### Étape 4 : Lister tous les todos (Admin ou User)

- **Méthode :** `GET`
- **URL :** `http://localhost:8080/api/todo`

---

## ⚙️ Configuration `appsettings.json`

```json
{
  "MongoDbSettings": {
    "ConnectionString": "mongodb://mongo:27017",  // "mongo" = nom du service Docker
    "DatabaseName": "TodoDb",
    "CollectionName": "Todos"
  },
  "Jwt": {
    "Key": "CetteCleSecreteDoit-EtreAuMoins32Caracteres!",
    "Issuer": "TodoApi",
    "Audience": "TodoApiUsers"
  }
}
```

> 🔒 En production, change la clé JWT par une vraie clé secrète longue et aléatoire.

---

## 📦 Dépendances NuGet

| Package | Utilité |
|---------|---------|
| `MongoDB.Driver` | Connexion à MongoDB |
| `Microsoft.AspNetCore.Authentication.JwtBearer` | Validation des tokens JWT |
| `System.IdentityModel.Tokens.Jwt` | Génération des tokens JWT |
| `Swashbuckle.AspNetCore` | Interface Swagger UI |

---

## 🐛 Problèmes fréquents

**❌ "Cannot connect to MongoDB"**
→ Vérifie que le service `mongo` est bien lancé : `docker-compose ps`

**❌ "401 Unauthorized"**
→ Tu n'as pas ajouté le token Bearer dans Swagger/Postman

**❌ "403 Forbidden"**
→ Ton compte n'a pas le rôle requis (ex: User essaie de faire un POST)

**❌ Port 8080 déjà utilisé**
→ Change `"8080:8080"` en `"8081:8080"` dans `docker-compose.yml`
