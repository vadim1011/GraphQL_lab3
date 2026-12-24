-- ============================================================================
-- ШПАРГАЛКА К ЗАЧЁТУ ПО БАЗАМ ДАННЫХ (PostgreSQL / pgAdmin 4)
-- Только базовые сортировки + краткая инструкция, куда нажимать
-- ============================================================================
-- КАК РАБОТАТЬ В PGADMIN 4 (ПО ШАГАМ):
--   1. В левом дереве раскрой: Servers -> твой сервер -> Databases.
--   2. Правой кнопкой по Databases -> Query Tool.
--   3. Выдели мышкой строку CREATE DATABASE credit_db; (без --) и нажми F5.
--      (В PostgreSQL создание базы нельзя запускать вместе с таблицами!)
--   4. В левом дереве правой кнопкой по Databases -> Refresh.
--   5. Нажми на появившуюся базу credit_db, затем открой для неё Query Tool
--      (иконка базы со стрелкой или ПКМ по credit_db -> Query Tool).
--      Проверь, что в заголовке вкладки написано credit_db.
--   6. Перетащи этот файл в окно редактора (или нажми иконку папки Open File).
--   7. Выдели блок ШАГ 2 (от DROP TABLE до конца INSERT ...;) и нажми F5.
--   8. Дальше выделяй мышкой по ОДНОМУ запросу SELECT ...; из ШАГ 3
--      и нажимай F5. Результат появится внизу во вкладке Data Output.
--
-- ЕСЛИ НУЖНО ПЕРЕДЕЛАТЬ ПОД ТЕМУ ПРЕПОДАВАТЕЛЯ:
--   - Поменяй имя таблицы items и названия колонок в CREATE TABLE, INSERT и SELECT.
--   - Ненужные колонки удали из CREATE TABLE, INSERT и VALUES (число должно совпадать).
--   - Если попросят редкий тип — раскомментируй нужную строку в конце CREATE TABLE.
-- ============================================================================

-- ШАГ 1. Создание базы данных (выполняется ОДИН раз и ОТДЕЛЬНО от остального)
-- CREATE DATABASE credit_db;


-- ШАГ 2. Создание таблицы с разными типами данных и заполнение
DROP TABLE IF EXISTS items;

CREATE TABLE items (
    id SERIAL PRIMARY KEY,                        -- автоинкремент (в MySQL: INT AUTO_INCREMENT)
    code CHAR(4) NOT NULL,                        -- строка фиксированной длины
    title VARCHAR(100) NOT NULL,                  -- строка до 100 символов (обязательная)
    category VARCHAR(50) DEFAULT 'Другое',        -- строка со значением по умолчанию
    description TEXT,                             -- длинный текст без ограничения длины
    quantity SMALLINT DEFAULT 0,                  -- маленькое целое число
    price DECIMAL(10, 2) NOT NULL,                -- точное дробное число (для денег)
    rating DOUBLE PRECISION,                      -- дробное число с плавающей точкой
    in_stock BOOLEAN DEFAULT TRUE,                -- логический тип: TRUE или FALSE
    release_date DATE,                            -- только дата ('ГГГГ-ММ-ДД')
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP -- дата и время (в MySQL: DATETIME)
    -- Если попросят добавить редкий тип (убери -- в начале нужной строки):
    -- , ext_id UUID DEFAULT gen_random_uuid()    -- уникальный идентификатор UUID
    -- , meta JSONB                               -- JSON, например '{"color": "black"}'
    -- , event_time TIME                          -- только время, например '14:30:00'
);

INSERT INTO items (code, title, category, description, quantity, price, rating, in_stock, release_date)
VALUES
    ('A001', 'Ноутбук', 'Техника', 'Рабочий ноутбук 15 дюймов', 5, 75000.00, 4.8, TRUE, '2026-10-01'),
    ('A002', 'Мышь', 'Техника', 'Беспроводная мышь', 20, 1500.50, 4.5, TRUE, '2026-11-15'),
    ('B001', 'Стол', 'Мебель', 'Письменный стол из дуба', 0, 12000.00, NULL, FALSE, '2026-09-20'),
    ('B002', 'Кресло', 'Мебель', 'Офисное кресло', 4, 18500.00, 4.7, TRUE, '2026-08-10'),
    ('C001', 'Рюкзак', 'Аксессуары', 'Городской рюкзак 20 л', 12, 4200.00, 4.2, TRUE, NULL);


-- ШАГ 3. Пять базовых видов сортировки (выделяй каждый SELECT отдельно и жми F5)

-- 1. По возрастанию (от меньшего к большему / А-Я; ASC можно не писать)
SELECT title, price
FROM items
ORDER BY price ASC;

-- 2. По убыванию (от большего к меньшему / Я-А)
SELECT title, price
FROM items
ORDER BY price DESC;

-- 3. По нескольким полям (категория А-Я, внутри неё цена от большей к меньшей)
SELECT category, title, price
FROM items
ORDER BY category ASC, price DESC;

-- 4. С условием WHERE и ограничением количества строк LIMIT
SELECT title, price
FROM items
WHERE in_stock = TRUE AND price > 2000
ORDER BY price DESC
LIMIT 3;

-- 5. По вычисляемому полю (стоимость остатка: цена * количество)
SELECT title, (price * quantity) AS total_cost
FROM items
ORDER BY total_cost DESC;
