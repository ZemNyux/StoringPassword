# StoringPassword

![C#](https://img.shields.io/badge/C%23-.NET-512BD4?style=flat-square&logo=csharp&logoColor=white)
![Security](https://img.shields.io/badge/topic-security-CC2927?style=flat-square&logo=shield&logoColor=white)

Демонстрация **безопасного хранения паролей** в .NET: хеширование пароля вместо хранения в открытом виде, работа с солью и проверка пароля при входе.

## Что демонстрирует

- Почему нельзя хранить пароли в открытом виде
- Хеширование пароля при регистрации
- Сравнение хеша при аутентификации

## Запуск

```bash
git clone https://github.com/ZemNyux/StoringPassword.git
cd StoringPassword
dotnet run --project StoringPassword
```

## Связанные проекты

- [ASP.NET-CORE-Cookies](https://github.com/ZemNyux/ASP.NET-CORE-Cookies) — аутентификация через куки
- [Session](https://github.com/ZemNyux/Session) — сессии и куки в ASP.NET Core
