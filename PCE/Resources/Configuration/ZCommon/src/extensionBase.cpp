typedef	struct stParameter 
{
	void*	pData;		
	uint16_t dataLength;
	uint16_t dataType;
	uint8_t	status;
	char mnemonic[50];
	ObjectUsageEnum usage;
	ObjectStorageEnum storage;
	bool readOnly;
	ParameterUnitEnum units;
	ModeBitStringEnum mode;
	Unsigned32 ddMemberID;
	Unsigned32 ddItemID;
} stParameter;

class extensionBase
{
	public : 
		extensionBase() {};
		virtual ~extensionBase();
		void*	get_all_parameters(uint16_t *nParams);
		void log_print(const char *format, ...);
		// void*	get_parameter(uint16_t index);
		// bool 	set_parameter(uint16_t index, void* param);
		void 	Dtor();

	private:

	protected:
		char extName[20];
		void *loaderAddress;
		uint16_t nParameters;
		stParameter*	pParameters;
		int runcntr;
		void init_parameter(stParameter *pParam, void *data, uint16_t size, uint16_t type,
									 char *mnemonic, ObjectUsageEnum usage, ObjectStorageEnum storage,
									 bool readOnly, ParameterUnitEnum units, ModeBitStringEnum mode,
									 Unsigned32 ddMemberID, Unsigned32 ddItemID);

};

void extensionBase::init_parameter(stParameter *pParam, void *data, uint16_t size, uint16_t type,
							 char *mnemonic, ObjectUsageEnum usage, ObjectStorageEnum storage, 
							 bool readOnly, ParameterUnitEnum units, ModeBitStringEnum mode, 
							 Unsigned32 ddMemberID, Unsigned32 ddItemID)							 
{
	pParam->pData = data;
	pParam->dataLength = size;
	pParam->dataType = type;
	strcpy(pParam->mnemonic, mnemonic);
	pParam->usage = usage;
	pParam->storage = storage;
	pParam->readOnly = readOnly;
	pParam->units = units;
	pParam->mode = mode;
	pParam->ddMemberID = ddMemberID;
	pParam->ddItemID = ddItemID;
}

void*	extensionBase::get_all_parameters(uint16_t *nParams)
{
	*nParams = nParameters;
	if (pParameters)
	{
		return pParameters;
	}
	else
	{
		log_print("[%s]get_all_parameters: no parameters available", extName);
		*nParams = 0;
	}
	return NULL;
}

void extensionBase::Dtor()
{
	if(pParameters && nParameters)
		free(pParameters);
	pParameters = NULL;
}

void log_vprint(void* loader, const char *format, va_list arg)
{
    char buffer[132];
    int size = vsnprintf(buffer, sizeof(buffer), format, arg);
    if ((unsigned int)size >= sizeof(buffer))
	{
        static const char ellipsis[] = "...\n";
        memcpy(&buffer[sizeof(buffer) - sizeof(ellipsis)], ellipsis, sizeof(ellipsis));
    }
    if (size > 0) 
	{
		log_exension_messages(loader, buffer);
    }
}

void log_vprint(const char *format, va_list arg)
{
    char buffer[132];
    int size = vsnprintf(buffer, sizeof(buffer), format, arg);
    if ((unsigned int)size >= sizeof(buffer))
	{
        static const char ellipsis[] = "...\n";
        memcpy(&buffer[sizeof(buffer) - sizeof(ellipsis)], ellipsis, sizeof(ellipsis));
    }
    if (size > 0) 
	{
		log_exension_messages(NULL, buffer);
    }
}

void log_print(const char *format, ...)
{
    va_list arg;
    va_start(arg, format);
    log_vprint(format, arg);
    va_end(arg);
}

void extensionBase::log_print(const char *format, ...)
{
    va_list arg;
    va_start(arg, format);
    log_vprint((void*)loaderAddress, format, arg);
    va_end(arg);
}
