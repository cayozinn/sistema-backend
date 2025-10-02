-- 1 - CRIAR O BANCO	
CREATE DATABASE programacao_do_zero;

-- USAR O BANCO
USE programacao_do_zero;

--CRIAR TABELA USUÁRIO
CREATE TABLE usuario (
id INT NOT NULL AUTO_INCREMENT,
nome VARCHAR(50) NOT NULL,
sobrenome VARCHAR(150) NOT NULL,
telefone VARCHAR(15) NOT NULL,
email VARCHAR(50) NOT NULL,
genero VARCHAR(20) NOT NULL,
senha VARCHAR(30) NOT NULL,
PRIMARY KEY (id)
);

-- CRIAR TABELA ENDEREÇO
CREATE TABLE endereco (
id INT NOT NULL AUTO_INCREMENT,
rua VARCHAR(250) NOT NULL,
numero VARCHAR(30) NOT NULL,
bairro VARCHAR(150) NOT NULL,
cidade VARCHAR(250) NOT NULL,
complemento VARCHAR(150) NULL,
cep VARCHAR(9) NOT NULL,
estado VARCHAR(2) NOT NULL,
primary key (id)
);

-- ALTERAR TABELA ENDEREÇO
ALTER TABLE endereco ADD usuario_id INT NOT NULL;

-- ADICIONAR CHAVE ESTRANGEIRA
ALTER TABLE endereco ADD CONSTRAINT FK_usuario FOREIGN KEY (usuario_id) REFERENCES usuario(id);


-- INSERIR USUÁRIO
INSERT INTO usuario(nome, sobrenome, telefone, email, genero, senha) 
VALUES ('Cayo', 'Eduardo',  '(19) 99500-5405', 'cayoe4835@gmail.com', 'Masculino', 'teste123')


-- SELECIONAR TODOS OS USUÁRIOS
SELECT * FROM usuario;

-- SELECIONAR 1 USUÁRIO ESPECÍFICO
SELECT * FROM usuario WHERE email = '...';

-- ALTERAR USUÁRIO
UPDATE usuario SET email = 'cayoedu077@gmail.com' WHERE id = 1;

-- EXCLUIR USUÁRIO
DELETE FROM usuario WHERE id = 1
-- EXCLUIR VARIOS USUÁRIOS
DELETE FROM usuario WHERE id IN (2,3,5);