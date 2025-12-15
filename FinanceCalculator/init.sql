-- Структура БД:
-- таблица goals:
-- name
-- target_sum
-- sum_now
-- deadline
-- description

CREATE TABLE goals (
	id SERIAL PRIMARY KEY,
	name VARCHAR(255) NOT NULL,
	target_sum NUMERIC(14,2) NOT NULL,
	sum_now NUMERIC(14,2) NOT NULL DEFAULT 0,
	deadline DATE,
	description TEXT
);