# Deploy da API na VPS

A API entra na rede Docker `infra`, junto com o proxy (HTTPS) e o MySQL já usados pelos outros sistemas. Nenhuma porta é publicada: só o proxy a acessa, em `aliance_api:8080`.

## 1. DNS

Registro `A` de `api.aliance.app.br` apontando para o IP da VPS.

## 2. Banco (uma vez)

Troque `mysql` pelo nome do contêiner do MySQL, se for outro (`docker ps`):

```bash
docker exec -it mysql mysql -uroot -p
```

```sql
CREATE DATABASE AlianceDb CHARACTER SET utf8mb4;
CREATE USER 'aliance'@'%' IDENTIFIED BY 'SENHA_FORTE';
GRANT ALL PRIVILEGES ON AlianceDb.* TO 'aliance'@'%';
```

As tabelas são criadas e atualizadas pela própria API ao subir.

## 3. API

```bash
git clone https://github.com/pedronet00/Aliance_Backend.git aliance-api
cd aliance-api
cp .env.example .env
chmod 600 .env
nano .env
docker compose up -d --build
docker compose ps        # deve chegar a "healthy" em até 1 minuto
docker compose logs -f api
```

## 4. Proxy

Se for Caddy, acrescente ao Caddyfile e recarregue:

```
api.aliance.app.br {
    reverse_proxy aliance_api:8080
}
```

Em outro proxy, aponte para `http://aliance_api:8080` e envie `X-Forwarded-For` e `X-Forwarded-Proto`. Teste: `curl https://api.aliance.app.br/health`.

## Atualizar

```bash
git pull && docker compose up -d --build
```

Faça antes um backup do banco:

```bash
docker exec mysql sh -c 'exec mysqldump --single-transaction --no-tablespaces -ualiance -p"$1" AlianceDb' _ 'SENHA_FORTE' > aliance-$(date +%F).sql
```

## Cuidados

- Não use `docker compose down -v`: apaga o volume `chaves`, e os links de convite e de senha já enviados deixam de valer.
- Rode uma única instância: as rotinas diárias (lembretes de escala, por exemplo) são executadas dentro da API.
- Não publique a porta 8080. A API confia no IP informado pelo proxy, e com a porta aberta qualquer um poderia forjá-lo.
