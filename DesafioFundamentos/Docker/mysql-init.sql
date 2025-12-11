CREATE DATABASE IF NOT EXISTS estacionamento;
USE estacionamento;
create table if not exists veiculos (
    id INT AUTO_INCREMENT PRIMARY KEY,
    dataCadastro DATE NOT NULL,
    placa VARCHAR(10) NOT NULL,
    valorTotal DECIMAL(10,2),
    permanencia bool not null default true
);
