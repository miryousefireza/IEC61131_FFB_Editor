
#define EXTENSION_NAME  "$POUName$"

#include "$POUName$.cpp"
///////////////////////////////////////////////// Extension Function Interfaces //////////////////////////////
extern "C" void *instantiate(void* pLoader)
{
	void *myPtr = malloc(sizeof($POUName$));
	if (!myPtr)
	{
		printk("[%s]Failed to allocate memory for \n", EXTENSION_NAME);
		return NULL;
	}
	printk("[%s]instantiate at address = 0x%X\n", EXTENSION_NAME, (uint32_t)myPtr);

	(($POUName$ *)myPtr)->Ctor(pLoader);
	return myPtr;
}

extern "C" void initialize(void *myPtr)
{
	if (!myPtr)
	{
		printk("[%s]Failed to allocate memory for extension\n", EXTENSION_NAME);
		return;
	}
	(($POUName$ *)myPtr)->initialize();
}

extern "C" void *get_all_parameters(void *myPtr, uint16_t *nParams)
{
	if (!myPtr)
	{
		printk("[%s]get_all_parameters didn't find extension\n", EXTENSION_NAME);
		return NULL;
	}
	printk("[%s]get_all_parameters at address = 0x%X\n", EXTENSION_NAME, (uint32_t)myPtr);
	return (($POUName$ *)myPtr)->get_all_parameters(nParams);
}

extern "C" void run_logic(void *myPtr)
{
	if (!myPtr)
	{
		printk("[%s]run_logic didn't find extension\n", EXTENSION_NAME);
		return;
	}
	(($POUName$ *)myPtr)->run_logic();
}

extern "C" int finalize(void *myPtr)
{
	if(!myPtr)
	{
		printk("[%s]finalize didn't find extension\n", EXTENSION_NAME);
		return -1;
	}
	printk("[%s]finalize extension at address = 0x%X\n", EXTENSION_NAME, (uint32_t)myPtr);
	(($POUName$ *)myPtr)->Dtor();
	free(($POUName$ *)myPtr);
	return 0;
}

EXPORT_SYMBOL(instantiate);
EXPORT_SYMBOL(initialize);
EXPORT_SYMBOL(get_all_parameters);
EXPORT_SYMBOL(run_logic);
EXPORT_SYMBOL(finalize);
