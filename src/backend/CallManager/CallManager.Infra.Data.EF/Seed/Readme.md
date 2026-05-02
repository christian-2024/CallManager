SqlServer usar o getdate() para pegar a data atual do banco de dados, e não a data do servidor onde a aplicação está rodando, para evitar problemas de fuso horário. Exemplo:

MySql Workbench usar o now() para pegar a data atual do banco de dados, e não a data do servidor onde a aplicação está rodando, para evitar problemas de fuso horário. Exemplo: