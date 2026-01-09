

# 📘 MINI TECHNICAL SPECIFICATION

## Catalog API (PostgreSQL + Dapper)

**Stack:**

* ASP.NET Web API
* **PostgreSQL**
* Dapper
* Clean Architecture (API / Application / Domain / Infrastructure)

---

## 🔹 ЭТАП 1. Бизнес-логика атрибутов продукта

### 🎯 Цель

Обеспечить, что продукт может иметь **только те атрибуты**, которые разрешены его категорией.

---

### 📌 Данные

Связи:

* Product → Category
* Category → Attribute (`CategoryAttribute`)
* Product → Attribute (`ProductAttribute`)

---

### 🔧 Задачи

1. Реализовать endpoint:

```
POST /product-attributes
```

2. При добавлении атрибута продукту:

* Проверить:

  * Product существует
  * Attribute существует
  * Attribute **привязан к категории продукта**
* Если хотя бы одно условие не выполнено:

  * Вернуть `400 Bad Request`
  * Сообщение:

    > Attribute is not allowed for product category

3. Запросы должны быть реализованы **через Dapper**, без EF.

---

### 🧠 Технические требования

* Использовать `EXISTS` или `JOIN`
* Все проверки выполняются **до INSERT**
* Использовать параметры (`@productId`, `@attributeId`)
* Бизнес-логика размещается в Application / Service layer

---

## 🔹 ЭТАП 3. Получение продукта с атрибутами (сложный SELECT)

### 🎯 Цель

Получать продукт вместе с категорией и атрибутами **одним запросом**.

---

### 🔧 Задачи

1. Реализовать endpoint:

```
GET /products/{id}/details
```

2. Ответ API:

```json
{
  "id": 1,
  "name": "iPhone 15",
  "category": {
    "id": 2,
    "name": "Smartphones"
  },
  "attributes": [
    {
      "id": 5,
      "name": "Color",
      "value": "Black"
    }
  ]
}
```

---

### 🧠 Технические требования

* Использовать `JOIN`:

  * products
  * categories
  * product_attributes
  * attributes
* Использовать **Dapper multi-mapping**
* Собрать результат вручную (Dictionary / Lookup)
* **Один SQL-запрос**

---

## 🔹 ЭТАП 4. Фильтрация продуктов по атрибутам

### 🎯 Цель

Реализовать гибкий поиск продуктов по атрибутам и категории.

---

### 🔧 Задачи

1. Реализовать endpoint:

```
GET /products
```

2. Поддерживаемые query-параметры:

* `categoryId`
* `attributes` (набор ключ–значение)

Пример запроса:

```
GET /products?categoryId=2&attributes[color]=black&attributes[memory]=256
```

---

### 🧠 Технические требования

* SQL должен:

  * Фильтровать по категории
  * Возвращать только продукты, у которых **есть ВСЕ указанные атрибуты**
* Использовать:

  * `WHERE EXISTS`
  * или `GROUP BY + HAVING`
* SQL формируется **динамически**
* Все параметры передаются безопасно (без конкатенации строк)

---

## 🎓 Результат для студента

После выполнения:

* Умение писать сложные SQL под PostgreSQL
* Понимание business rules
* Опыт реальной фильтрации данных
* Навык работы с Dapper на уровне junior+
