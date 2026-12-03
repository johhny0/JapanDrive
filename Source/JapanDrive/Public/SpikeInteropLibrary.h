#pragma once

#include "CoreMinimal.h"
#include "Kismet/BlueprintFunctionLibrary.h"
#include "SpikeInteropLibrary.generated.h"

/**
 * Phase 0 spike (P0-05): a native function that both Blueprint and C# can call.
 */
UCLASS()
class JAPANDRIVE_API USpikeInteropLibrary : public UBlueprintFunctionLibrary
{
	GENERATED_BODY()

public:
	UFUNCTION(BlueprintCallable, Category = "JapanDrive|Spike")
	static FString GetNativeMessage();
};
