# To-Do List API — Swagger

API simples de **lista de tarefas** em **.NET 8 (ASP.NET Core)**, com armazenamento **em memória** (via `ConcurrentDictionary`).
A documentação e os testes dos endpoints podem ser feitos pelo **Swagger UI**.

> **Importante:** os dados ficam somente em memória. Se reiniciar a API, as tarefas são perdidas.

---

## Requisitos

- **.NET SDK 8.0**
- (Opcional) Visual Studio 2022 / Rider / VS Code

---

## Como rodar

### 1) Visual Studio (mais simples)

1. Abra a solução `To-Do_List.sln`
2. Defina o projeto **To-Do_List.API** como *Startup Project*
3. Rode (F5 / Ctrl+F5)
4. Abra o Swagger:
   - `https://localhost:7193/swagger`
   - ou `http://localhost:5218/swagger`

> Se a porta estiver diferente, verifique o log do console ao iniciar a aplicação.

---

## Abrir o Swagger

Após iniciar o projeto, abra no navegador:

- `https://localhost:7193/swagger`
- `http://localhost:5218/swagger`

---

## Testar endpoints no Swagger

No Swagger UI, você consegue executar os endpoints diretamente.

Fluxo recomendado para validar a API:
1. **POST** (criar tarefa)
2. **GET** (listar tarefas) e copie um `id`
3. **GET {id}** (buscar por id)
4. **PUT {id}** (atualizar)
5. **DELETE {id}** (remover)

---

## Exemplo de Body (RequestTaskJson)

Use este JSON no Swagger em endpoints de **POST/PUT**:

```json
{
  "name": "Estudar Swagger",
  "description": "Testar endpoints no Swagger UI",
  "priority": 1,
  "dueDate": "2026-02-10T00:00:00",
  "status": 0
}
```

---

## Enums (valores aceitos)

### PriorityType
- `0` = High
- `1` = Medium
- `2` = Low

### StatusType
- `0` = Pending
- `1` = InProgress
- `2` = Completed

> Se você enviar um número fora desses valores, a API deve retornar erro (validação manual no UseCase).

---

---

## Observação sobre persistência
Este projeto usa **memória** para guardar tarefas. Para persistência real, o próximo passo é integrar um banco.
