# CertificateDemo

証明書を使った暗号化・復号の確認用

## 結果

### Server->Client

#### 証明書送信

[Subject]
  CN=CertificateDemo

[Issuer]
  CN=CertificateDemo

[Serial Number]
  1F3EDAE12FC66B2C

[Not Before]
  2026/01/07 21:39:02

[Not After]
  2027/01/08 21:39:02

[Thumbprint]
  BD41D3F0D19DCE9C8B8E8D50A281CAF1C5054ACE

---

### Clisent->Server

#### [AES 共通鍵を公開鍵を利用して暗号化]

SwOUBSTdcUvwaYWsHWXVSGGquKOdfMP1xGmOElWwwCFtHlXgWii6rA3oNyTCRL6EKWrUVL5n4P3quMxbPmvaZASvjPFlYlwaNoVhFkAzSAvXd5d+rdQFbjYj2SynQiAx/KuD7Hk+ogRUhh2mKxb/7rt21j1HSGF8vP7NrRqmtBGhb8NBZgEtjcCqfVRuxn5yCsEhMPWFQyND90O8YMNBmRqorBETG7Fsa5wQTSWLpsCe8iYs9DjfB1bbfXZIDhoW1YC+sIObEOdhkoh6eewATrC095kkgvex6S1H29bkftW6KZdEcKYOtikRRohMJBTvZka7Sl6tJcddxeu1qvJOzA==  

e4SYhaywuFMwdIOxpf2/8l0gaMzfgwMHZxHGB2KQR/WikubWmEuauO0/yhdj+kTgdNSZQED6U6XV39QTxVYGqeDMMFCCai8FqiupBPMXWohMkLxKJdCwpSb1/25ulcsS1LKTzcmi3fk97xJi7GRw/MtCSvmYbZSFja6bmZ0/1a893qE5DYTOyyKJlqq/Q5gpWtjLQ/csDv+PtwmRzUYp9eeGHxcoU0IvVk8RpS9rivfw2CyuAL+sicEYXuLfWb8plp17/+6W7aTnPk9DEHD+JFJt+2R9WeQdr5zQHOER+MRCghkWGSbQMURc/zidAwkkdcROtVZ8ApccjhHY9jGuSA==  

---

### Server->Client2

#### [AES 共通鍵を秘密鍵を用いて復号]

SBbPorziR4n56oqpd6ZntlMuhRK6d+5wBS1+glOxvlc=  
4/3rv7K/aw2y+4pGd6VjKA==  

---

### Server->Client(Message)

「*サーバからクライアントへメッセージ*」を送信

#### Message暗号化(Server)

uD7aRNoMFB6Tj2v51GquRKqCols5NBWCdWQjibHHQC2rhn/8Fv7hXBPaAMBaJJvuah8UrENqjFS8UrgdN5Au9w==  

#### Signature生成(Server)

gr4yt7kZEJ625dyla2cSh50ZYasY4LRVa9VWIl9HkYqzy2EHVd5DHpvd6EvY+0fcTBcYRWBQR1RyJ55aPXDrOWTygXz8z2BAlniCGus/XHhOEcuwE7LPDjue2AgNtNJlF9/kzywpj+ryR9Uzim5VaC3IwFUjHbb/efzuZzQ9ZtDaeAfH28C8XL7+65wXhfZaVeoysEIls4vMXeMFBJkriZl11exXt/U6TFiwEqY1mFV7VB6k1BXEHDC+jUeF+oUkzdi/A4350osZa2HDfs+nZPdkVIXIkXyUAY2sU+eTljQOL+UuEyv5RjDL/P078qPIU+UnjXzdv9OU8E+kcSbK3A==  

#### Message復号(Client)

サーバからクライアントへメッセージ  

Signature Verify:True  

---

### Client->Server(Message)

「*クライアントからサーバへメッセージ*」を送信

#### Message暗号化(Client)

sqGNL/X+whiWJQD52rrpQkzvxprI4BEKRT39jt/vOrkSa0R6N08dnG4aZ3FOrzhlgurDLT3JdLAF7f5esO+1yg==  

#### Message復号(Server)

クライアントからサーバへメッセージ
