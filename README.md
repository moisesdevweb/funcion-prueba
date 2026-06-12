# funcion-prueba - Azure Function de prueba

Repo aparte (NO el de 5amclub) para verificar que el despliegue continuo desde
GitHub a una Function App de **Consumo flexible (Flex Consumption)** funciona.

Runtime: **.NET 8 isolated worker**.

## 1. Crea el repo nuevo en GitHub

En GitHub: New repository -> nombre, por ejemplo `funcion-prueba` -> Create.
Dejalo VACIO (sin README ni .gitignore desde GitHub).

## 2. Sube estos archivos

Desde esta carpeta:

```bash
git init
git add .
git commit -m "Funcion HTTP de prueba"
git branch -M main
git remote add origin https://github.com/moisesdevweb/funcion-prueba.git
git push -u origin main
```

## 3. Apunta Azure a este repo

En la pantalla de creacion de la Function App, pestania "Implementacion":
- Repositorio: cambia `5amclub` por `funcion-prueba`
- Rama: `main`

Luego "Revisar y crear".

## 4. Probar

En GitHub > pestania "Actions" ves el despliegue (verde = OK). Despues abre:

```
https://<nombre-de-tu-app>.azurewebsites.net/api/HttpExample
https://<nombre-de-tu-app>.azurewebsites.net/api/HttpExample?name=Moises
```
