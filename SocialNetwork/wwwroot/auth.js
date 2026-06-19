document.getElementById('registerBtn').addEventListener('click', async () => {
    // 1. Собираем данные из полей HTML
    const userNameInput = document.getElementById('username').value;
    const emailInput = document.getElementById('email').value;
    const passwordInput = document.getElementById('password').value;

    const errorBlock = document.getElementById('errorBlock');
    errorBlock.innerText = ''; // Очищаем старые ошибки

    // Формируем объект, который в точности повторяет ваш RegisterDto
    const registrationData = {
        userName: userNameInput,
        email: emailInput,
        password: passwordInput
    };

    try {
        // 2. Отправляем POST запрос на ваш C# контроллер
        const response = await fetch('/api/account/register', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify(registrationData) // Превращаем в JSON текст
        });

        const result = await response.json();

        // 3. Проверяем ответ сервера
        if (response.ok) {
            alert(result.message); // "Пользователь успешно зарегистрирован!"
            // Здесь в будущем можно перенаправить на страницу логина
        } else {
            // Если ModelState.IsValid выдал false, выводим ошибки на экран
            if (result.errors) {
                // Превращаем объект ошибок в понятный текст
                errorBlock.innerText = Object.values(result.errors).flat().join('\n');
            } else {
                errorBlock.innerText = result.message || 'Ошибка регистрации';
            }
        }
    } catch (error) {
        errorBlock.innerText = 'Не удалось связаться с сервером';
        console.error('Ошибка:', error);
    }
});
