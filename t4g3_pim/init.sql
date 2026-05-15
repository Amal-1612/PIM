DROP TABLE IF EXISTS product_change CASCADE;
DROP TABLE IF EXISTS specifications CASCADE;
DROP TABLE IF EXISTS prices CASCADE;
DROP TABLE IF EXISTS products CASCADE;
DROP TABLE IF EXISTS suppliers CASCADE;
DROP TABLE IF EXISTS categories CASCADE;

--Tabel 1 (categories):
CREATE TABLE categories (
                            id SERIAL PRIMARY KEY,
                            name        VARCHAR(255) NOT NULL UNIQUE,
                            description TEXT
);

--Tabel 2 (suppliers):
CREATE TABLE suppliers
(
    id    SERIAL PRIMARY KEY,
    name  VARCHAR(255) NOT NULL UNIQUE,
    phone VARCHAR(20)
);

--Tabel 3 (products):
CREATE TABLE products(
                         id SERIAL PRIMARY KEY,
                         name VARCHAR (255) NOT NULL,
                         category_id INT NOT NULL,
                         supplier_id INT,
                         FOREIGN KEY (category_id) REFERENCES categories(id),
                         FOREIGN KEY (supplier_id) REFERENCES suppliers(id)
);


--Tabel 4 (prices):
CREATE TABLE prices(
                       id SERIAL PRIMARY KEY,
                       product_id INT NOT NULL,
                       value DECIMAL(10,2) NOT NULL,
                       FOREIGN KEY (product_id) REFERENCES products(id)
);

--Tabel 5 (specifications):
CREATE TABLE specifications(
                               id SERIAL PRIMARY KEY,
                               product_id INT NOT NULL,
                               value TEXT NOT NULL,
                               specification_key VARCHAR (255) NOT NULL,
                               FOREIGN KEY (product_id) REFERENCES products(id)
);

--Tabel 6 (product change)
CREATE TABLE product_change(
    id SERIAL PRIMARY KEY,
    product_id INT NOT NULL,
    change TEXT NOT NULL,
    old_value TEXT,
    new_text TEXT,
    changed_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);