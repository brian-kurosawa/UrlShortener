# Url Shortener

## Introdução

        Este projeto visa encurtar URLs a fim de permitir seu compartilhamento em plataformas com limitações de caracteres como, por exemplo, no envio de SMS.

## Arquitetura

    A fim de isolar e proteger a complexidade da regra de negócio deste projeto, utilizou-se Domain Driven Design (ddd) e arquitetura em camadas. Assim, a regra de negócio ficará protegida caso alguma integração mudar futuramente.

    A flexibilidade desta organização permite alterações em componentes e frameworks sem alterar as classes de domínio, dando mais segurança e manutenibilidade. Em adição, a devida separação dasresponsabilidades facilitou a escrita de testes unitários para garantir refatorações, com a certeza de que efeitos colaterais ou quebras seriam mapeados.

## Regras de negócio

* O ID é gerado utilizando o sistema base 62. Dado um alfabeto maiúsculo e minúsculo, em conjunção com números de zero a nove, um valor é escolhido aleatoriamente para preencher o ID final.
* Os dados são persistidos em um banco mysql
* URLs expiram após noventa dias
* É possível passar uma data de expiração personalizada
* Não é permitido inserir URLs inválidas

## Linguagem

    Este projeto foi desenvolvido em C#, utilizando a versão 9 do dotnet e o ORMEntity Framework Core. O banco de dados foi escrito em mysql.

## Como executar

  Para executar o projeto, na pasta raiz, utilize o comando docker compose up --build. Este comando subirá containers da aplicação, banco de dados e testes de integração.

O teste de integração é executado automaticamente para verificar o funcionamento das rotas.

Dada a complexidade de inclusão dos testes unitários no docker, por terem sido escritos com testcontainers, estes não possuem serviços no compose. Então, tendo o dotnet 9 instalado, muda para o diretório de testes

```
cd src/test/UrlShortener.UnitTests
```

E execute o comando dotnet test

## Exemplos

Seguem exemplos de requisições e respostas da API.

### Requisições

Redirecionar URL

```
curl --request GET \
  --url http://localhost:8080/joMqVQf \
```

Visualizar URL

```
curl --request GET \
  --url http://localhost:8080/v1/urls/joMqVQf \
```

Encurtar URL

```
curl --request POST \
  --url http://localhost:8080/v1/urls \
  --header 'Content-Type: application/json' \
  --data '{
    "originalUrl": "https://www.itau.com.br",
    "expiresAt": null
}'
```

### Respostas

Encurtar URL

```
{
  "data": {
    "id": "zzWcjdw",
    "shortUrl": "http://localhost/zzWcjdw",
    "originalUrl": "https://www.itau.com.br",
    "createdAt": "2026-03-11T16:19:00.3827248+00:00",
    "ExpirationDate": "2026-06-09T16:19:00.3827265+00:00"
  }
}
```

Visualizar URL

```
{
  "data": {
    "id": "zzWcjdw",
    "shortUrl": "http://localhost/zzWcjdw",
    "originalUrl": "https://www.itau.com.br",
    "createdAt": "2026-03-11T16:19:00",
    "ExpirationDate": "2026-06-09T16:19:00",
    "clickCount": 0
  }
```