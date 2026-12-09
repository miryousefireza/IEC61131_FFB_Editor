

void SFCActionBlockList::reserve(size_t new_cap)
{
    if (new_cap <= cap)
        return;
    // SFCActionBlock **new_data = new SFCActionBlock *[new_cap];
    SFCActionBlock **new_data = static_cast<SFCActionBlock **>(z_cpp_new_arr(new_cap * sizeof(SFCActionBlock *)));
    if (!new_data)
        return;
    for (size_t i = 0; i < sz; ++i)
        new_data[i] = data[i];
    z_cpp_delete_arr(data, cap * sizeof(SFCActionBlock *));
    data = new_data;
    cap = new_cap;
}

SFCActionBlockList::SFCActionBlockList() : data(nullptr), sz(0), cap(0)
{
}

SFCActionBlockList::~SFCActionBlockList()
{
    z_cpp_delete_arr(data, cap * sizeof(SFCActionBlock *));
}

// Copy constructor
SFCActionBlockList::SFCActionBlockList(const SFCActionBlockList &other) : data(nullptr), sz(other.sz), cap(other.sz)
{
    if (sz > 0)
    {
        data = static_cast<SFCActionBlock **>(z_cpp_new_arr(cap * sizeof(SFCActionBlock *)));
        for (size_t i = 0; i < sz; i++)
            data[i] = other.data[i];
    }
}

// Copy assignment
SFCActionBlockList &SFCActionBlockList::operator=(SFCActionBlockList &other)
{
    if (this != &other)
    {
        SFCActionBlockList temp(other);
        swap(temp);
    }
    return *this;
}

// Move constructor
SFCActionBlockList::SFCActionBlockList(SFCActionBlockList &&other) noexcept : data(nullptr), sz(0), cap(0)
{
    swap(other);
}

// Move assignment
SFCActionBlockList &SFCActionBlockList::operator=(SFCActionBlockList &&other) noexcept
{
    if (this != &other)
    {
        z_cpp_delete_arr(data, cap * sizeof(SFCActionBlock *));
        data = other.data;
        sz = other.sz;
        cap = other.cap;
        other.data = nullptr;
        other.sz = other.cap = 0;
    }
    return *this;
}

void SFCActionBlockList::swap(SFCActionBlockList &other) noexcept
{
    std::swap(data, other.data);
    std::swap(sz, other.sz);
    std::swap(cap, other.cap);
}

// --- Capacity ---
size_t SFCActionBlockList::size()
{
    return sz;
}
bool SFCActionBlockList::empty()
{
    return sz == 0;
}
size_t SFCActionBlockList::capacity()
{
    return cap;
}

void SFCActionBlockList::resize(size_t count, SFCActionBlock *&value)
{
    if (count < sz)
    {
        for (size_t i = count; i < sz; ++i)
        {
            // delete data[i]; // destroy excess elements
            // data[i]->~SFCActionBlock();
            // z_cpp_delete(data[i], sizeof(SFCActionBlock));
        }
    }
    else if (count > sz)
    {
        reserve(count);
        for (size_t i = sz; i < count; ++i)
            data[i] = value; // placement new
    }
    sz = count;
}

// --- Element access (list does not have [], but we add for convenience) ---
SFCActionBlock *&SFCActionBlockList::front()
{
    static SFCActionBlock* dummy = nullptr;
    if (empty())
    {
        log_print("\empty list");
        return dummy;
    }
    return data[0];
}

SFCActionBlock *&SFCActionBlockList::back()
{
    static SFCActionBlock* dummy = nullptr;
    if (empty())
    {
        log_print("\empty list");
        return dummy;
    }
    return data[sz - 1];
}

// Random access (not in std::list, but available here because of array)
SFCActionBlock *&SFCActionBlockList::operator[](size_t index)
{
    return data[index];
}

// --- Modifiers ---
void SFCActionBlockList::push_back(SFCActionBlock *&value)
{
    if (sz == cap)
        reserve(cap == 0 ? 1 : cap * 2);
    data[sz] = value; // construct in place
    ++sz;
}

void SFCActionBlockList::push_front(SFCActionBlock *&value)
{
    if (sz == cap)
        reserve(cap == 0 ? 1 : cap * 2);
    // shift all elements to the right by 1
    for (size_t i = sz; i > 0; --i)
        data[i] = data[i - 1];
    data[0] = value;
    ++sz;
}

void SFCActionBlockList::pop_back()
{
    if (empty())
    {
        log_print("\pop_back on empty list");
        return;
    }
    // data[sz - 1]->~SFCActionBlock();
    // z_cpp_delete(data[sz - 1], sizeof(SFCActionBlock));
    --sz;
}

void SFCActionBlockList::pop_front()
{
    if (empty())
    {
        log_print("\pop_front on empty list");
        return;
    }
    // data[0]->~SFCActionBlock();
    // z_cpp_delete(data[0], sizeof(SFCActionBlock));
    for (size_t i = 0; i < sz - 1; ++i)
        data[i] = data[i + 1];
    --sz;
}

void SFCActionBlockList::insert(size_t pos, const SFCActionBlock *&value)
{
    if (pos > sz)
    {
        log_print("insert position out of range");
        return;
    }
    if (sz == cap)
        reserve(cap == 0 ? 1 : cap * 2);
    // shift elements from pos to the right
    for (size_t i = sz; i > pos; i--)
        data[i] = data[i - 1];
    data[pos] = (SFCActionBlock *)value;
    ++sz;
}

void SFCActionBlockList::erase(size_t pos)
{
    if (pos >= sz)
    {
        log_print("\erase position out of range");
        return;
    }
    // data[pos]->~SFCActionBlock();
    // z_cpp_delete(data[pos], sizeof(SFCActionBlock));
    for (size_t i = pos; i < sz - 1; ++i)
        data[i] = data[i + 1];
    --sz;
}

void SFCActionBlockList::clear()
{
    for (size_t i = 0; i < sz; i++)
    {
        // data[i]->~SFCActionBlock();
        // z_cpp_delete(data[i], sizeof(SFCActionBlock));
    }
    sz = 0;
}

SFCActionBlockList::iterator SFCActionBlockList::begin()
{
    return data;
}

SFCActionBlockList::iterator SFCActionBlockList::end()
{
    return data + sz;
}

SFCActionBlockList::iterator SFCActionBlockList::insert(iterator pos, SFCActionBlock **first, SFCActionBlock **last)
{
    // pos must be between begin() and end()
    if (pos < begin() || pos > end())
    {
        log_print("insert position out of range");
    }

    size_t index = pos - begin(); // position as index
    size_t count = std::distance(first, last);
    if (count == 0)
        return begin() + index;

    // Ensure enough capacity
    if (sz + count > cap)
    {
        size_t new_cap = std::max(cap * 2, sz + count);
        reserve(new_cap);
    }

    // Shift elements from index to end() right by 'count' positions
    for (size_t i = sz; i > index; --i)
    {
        // Move-construct and destroy later, or just relocate
        data[i + count - 1] = data[i - 1];
    }

    // Copy the range into the gap
    size_t i = index;
    for (SFCActionBlock **it = first; it != last; ++it, ++i)
    {
        data[i] = *it; // copy-construct into free memory
    }

    sz += count;
    return begin() + index;
}

void SFCActionBlockList::unique()
{
    if (sz < 2)
        return;

    size_t write = 1; // position to write next unique element
    for (size_t read = 1; read < sz; ++read)
    {
        if (!(data[read] == data[write - 1]))
        {
            // move or copy current element to write position
            if (write != read)
                data[write] = data[read];
            ++write;
        }
    }
    // destroy the excess elements
    for (size_t i = write; i < sz; ++i)
    {
        // data[i]->~SFCActionBlock();
        // z_cpp_delete(data[i], sizeof(SFCActionBlock));
    }
    // delete data[i];
    sz = write;
}

void SFCActionBlockList::remove(SFCActionBlock *value)
{
    size_t write = 0;
    for (size_t read = 0; read < sz; ++read)
    {
        if (!(data[read] == value))
        {
            if (write != read)
                data[write] = data[read];
            ++write;
        }
    }
    // Destroy the removed elements
    for (size_t i = write; i < sz; ++i)
    {
        // data[i]->~SFCActionBlock();
        // z_cpp_delete(data[i], sizeof(SFCActionBlock));
    }
    sz = write;
}

void SFCActionBlockList::merge(SFCActionBlockList &other)
{
    // Do nothing if merging with itself (undefined behavior in std::list)
    if (this == &other)
        return;

    // Create new merged array
    SFCActionBlock **new_data = static_cast<SFCActionBlock **>(z_cpp_new_arr((sz + other.sz) * sizeof(SFCActionBlock *)));
    size_t i = 0, j = 0, k = 0;

    for(i = 0; i < sz; i++)
        new_data[i++] = data[i++];
    for(; i < sz + other.sz ; i++)
        new_data[i++] = other.data[i++];

    z_cpp_delete_arr(data, cap * sizeof(SFCActionBlock *));

    // Move to new storage
    data = new_data;
    sz = sz + other.sz;
    cap = sz; // capacity exactly fits (or you may keep larger capacity)

    unique();
}
