
// #include <iostream>
// #include <stdexcept>
// #include <algorithm>   // for std::copy, std::copy_backward

class SFCActionBlock;

class SFCActionBlockList {
private:
    SFCActionBlock** data;          // dynamic array
    size_t sz;        // current number of elements
    size_t cap;       // allocated capacity

    void reserve(size_t new_cap);
public:
    // --- Constructors / Destructor ---
    SFCActionBlockList();

    ~SFCActionBlockList();

    // Copy constructor
    SFCActionBlockList(const SFCActionBlockList& other);

    // Copy assignment
    SFCActionBlockList& operator=(SFCActionBlockList& other);

    // Move constructor
    SFCActionBlockList(SFCActionBlockList&& other);

    // Move assignment
    SFCActionBlockList& operator=(SFCActionBlockList&& other);

    void swap(SFCActionBlockList& other);

    // --- Capacity ---
    size_t size();
    bool empty();
    size_t capacity();

    void resize(size_t count, SFCActionBlock*& value);

    // --- Element access (list does not have [], but we add for convenience) ---
    SFCActionBlock*& front();
    SFCActionBlock*& back();
    SFCActionBlock*& operator[](size_t index);

    // --- Modifiers ---
    void push_back(SFCActionBlock*& value);
    void push_front(SFCActionBlock*& value);
    void pop_back();
    void pop_front();
    void insert(size_t pos, const SFCActionBlock*& value);
    void erase(size_t pos);
    void clear();    // --- Simple iterator support (to mimic list) ---
    using iterator = SFCActionBlock**;
    using const_iterator = const SFCActionBlock**;

    iterator insert(iterator pos, SFCActionBlock** first, SFCActionBlock** last);
    iterator begin(); 
    iterator end();

    void unique();
    void remove(SFCActionBlock* value);
    void merge(SFCActionBlockList& other);
};


