#pragma once

#include "CoreMinimal.h"
#include "Modules/ModuleManager.h"

class Fmyde01Module : public IModuleInterface
{
public:
    virtual void StartupModule() override;
    virtual void ShutdownModule() override;
};
