USE pokemon_db;

CREATE TABLE IF NOT EXISTS trainer_transactions (
    trainer_id INT AUTO_INCREMENT PRIMARY KEY,
    trainer_name VARCHAR(100) NOT NULL,
    region_name VARCHAR(100) NOT NULL,
    contact_number VARCHAR(30),
    email VARCHAR(100),
    status VARCHAR(20) NOT NULL DEFAULT 'Active',
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE IF NOT EXISTS pokemon_transactions (
    pokemon_id INT AUTO_INCREMENT PRIMARY KEY,
    pokemon_name VARCHAR(100) NOT NULL,
    type_name VARCHAR(100) NOT NULL,
    pokedex_no INT,
    description VARCHAR(255),
    status VARCHAR(20) NOT NULL DEFAULT 'Available',
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE IF NOT EXISTS trainer_pokemon_transactions (
    assignment_id INT AUTO_INCREMENT PRIMARY KEY,
    trainer_name VARCHAR(100) NOT NULL,
    pokemon_name VARCHAR(100) NOT NULL,
    nickname VARCHAR(100),
    level INT NOT NULL DEFAULT 1,
    caught_date DATE NOT NULL,
    status VARCHAR(20) NOT NULL DEFAULT 'Active',
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
);

INSERT INTO trainer_transactions (trainer_name, region_name, contact_number, email, status)
VALUES
('Ash Ketchum', 'Kanto', '09170000001', 'ash@fujipoot.edu', 'Active'),
('Misty Waterflower', 'Kanto', '09170000002', 'misty@fujipoot.edu', 'Active'),
('Brock Harrison', 'Kanto', '09170000003', 'brock@fujipoot.edu', 'Active')
ON DUPLICATE KEY UPDATE trainer_name = trainer_name;

INSERT INTO pokemon_transactions (pokemon_name, type_name, pokedex_no, description, status)
VALUES
('Pikachu', 'Electric', 25, 'Electric mouse Pokemon', 'Available'),
('Bulbasaur', 'Grass', 1, 'Seed Pokemon', 'Available'),
('Charmander', 'Fire', 4, 'Lizard Pokemon', 'Available')
ON DUPLICATE KEY UPDATE pokemon_name = pokemon_name;

INSERT INTO trainer_pokemon_transactions (trainer_name, pokemon_name, nickname, level, caught_date, status)
VALUES
('Ash Ketchum', 'Pikachu', 'Sparky', 15, CURRENT_DATE(), 'Active'),
('Misty Waterflower', 'Bulbasaur', 'Leafy', 12, CURRENT_DATE(), 'Active')
ON DUPLICATE KEY UPDATE trainer_name = trainer_name;
