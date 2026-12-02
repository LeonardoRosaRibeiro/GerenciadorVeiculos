CREATE DATABASE IF NOT EXISTS locadora_db;
USE locadora_db;

CREATE TABLE IF NOT EXISTS veiculos (
   id INT AUTO_INCREMENT PRIMARY KEY,
   modelo VARCHAR(100) NOT NULL,
   tipo VARCHAR(50) NOT NULL,
   valor_diaria DECIMAL(10, 2) NOT NULL,
   valor_seguro DECIMAL(10, 2) NOT NULL,
   dado_especifico INT NOT NULL
);

INSERT INTO veiculos (modelo, tipo, valor_diaria, valor_seguro, dado_especifico) VALUES
('Onix', 'Carro', 120.00, 12.00, 4),
('Titan 160', 'Moto', 80.00, 12.00, 160);