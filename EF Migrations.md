### DEVELOPMENT
``` powershell
$env:DbSource='(localdb)'
$env:DbUser='sa'
$env:DbPwd='WqAUj)vFK1w{-!-rGET4+N'
```

### Construction
``` powershell 
$env:DbCatalog='SocoRef-dev'
$DalProject='SocoAuth.DAL.Construction'
$WebProject='SocoAuth.Web.Construction'
$NewMigration = 'complete-schema'
$PreviousMigration = 'UserName_Length'
$dbContext='SocoAuthContextConstruction'

```

### SocoOutreMer
``` powershell 
$env:DbCatalog='SocoOutreMer-dev'
$DalProject='SocoAuth.Web.OutreMer'
$Webproject='SocoAuth.Web.OutreMer'
$NewMigration = 'init'
$PreviousMigration = ''
$dbContext='SocoAuthContextOutreMer'
```

### Montée de version
``` powershell
add-migration -Project $DalProject -StartupProject $WebProject -Context $dbContext -name auth.$NewMigration
update-database -Project $DalProject -StartupProject $WebProject -Context $dbContext

```

### Retour arrière
``` powershell
update-database -Project $DalProject -StartupProject $WebProject -Context $dbContext -v auth.$PreviousMigration
remove-migration -Project $DalProject -StartupProject $WebProject -Context $dbContext

```

### EF Bundle
``` powershell
dotnet-ef migrations bundle --project src/$DalProject --startup-project src/$WebProject --context $dbContext --output ../EF.Auth.Migration.Bundle.exe --verbose --no-build --configuration Release
``` 
