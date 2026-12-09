
class Parameter_$StructName$ : public Parameter_Record
{
public:
	__Sfc_Activation SubIndex;
	__Sfc_Activation LocalCopy;

	Parameter_$StructName$(const char *mnemonic, ObjectUsageEnum usage, ObjectStorageEnum storage, bool readOnly, ParameterUnitEnum units, ModeBitStringEnum mode, Unsigned32 ddMemberID, Unsigned32 ddItemID ) 
		:	Parameter_Record(mnemonic, usage, storage, readOnly, units, mode, ddMemberID, ddItemID, &SubIndex, &LocalCopy, $NumberOfElements$, sizeof(SubIndex))

	{
		Unsigned8 temp1 [] = {$typesArray$};
		Unsigned8 temp2 [] = {$sizesArray$};
		types = new Unsigned8[$NumberOfElements$];
		sizes = new Unsigned8[$NumberOfElements$];
		memcpy(types, temp1, $NumberOfElements$*sizeof(Unsigned8)); 
		memcpy(sizes, temp2, $NumberOfElements$*sizeof(Unsigned8)); 
	}
};

