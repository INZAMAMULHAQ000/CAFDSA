import sys

with open('BlazorApp1/Components/Pages/TaskDetail.razor', 'r', encoding='utf-8') as f:
    lines = f.readlines()

new_left_blocks = r"""                                         <div class="row g-2 mb-3">
                                             <div class="col-md-6 border-end pe-3">
                                                <div class="row g-2 align-items-center mb-2">
                                                    <label class="col-4 small text-primary text-decoration-underline cursor-pointer" @onclick="OpenReporterProfile">Raised by</label>
                                                    <div class="col-8">
                                                        <div class="input-group input-group-sm">
                                                            <InputSelect TValue="int?" Value="task.ReporterProfileId" ValueExpression="@(() => task.ReporterProfileId)" ValueChanged="@((int? val) => OnReporterChanged(val))" class="form-select">
                                                                <option value="">No selection</option>
                                                                @foreach(var r in reporterProfiles) { <option value="@r.Id">@r.FullName</option> }
                                                            </InputSelect>
                                                            <button type="button" class="btn btn-outline-secondary" @onclick="OpenNewReporterProfile">+</button>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="row g-2 align-items-center mb-2">
                                                    <label class="col-4 small">Location</label>
                                                    <div class="col-8">
                                                        <div class="input-group input-group-sm">
                                                            <InputSelect @bind-Value="task.LocationId" class="form-select">
                                                                <option value="">No selection</option>
                                                                @foreach(var l in locations) { <option value="@l.Id">@l.Name</option> }
                                                            </InputSelect>
                                                            <button type="button" class="btn btn-outline-secondary" @onclick="() => showLocationModal = true">+</button>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="row g-2 align-items-center mb-2">
                                                    <label class="col-4 small">Building</label>
                                                    <div class="col-8">
                                                        <div class="input-group input-group-sm">
                                                            <InputSelect @bind-Value="task.BuildingId" class="form-select">
                                                                <option value="">No selection</option>
                                                                @foreach(var b in buildings) { <option value="@b.Id">@b.Name</option> }
                                                            </InputSelect>
                                                            <button type="button" class="btn btn-outline-secondary" @onclick="() => showBuildingModal = true">+</button>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="row g-2 align-items-center mb-2">
                                                    <label class="col-4 small">Floor</label>
                                                    <div class="col-8"><InputText @bind-Value="task.Floor" class="form-control form-control-sm" /></div>
                                                </div>
                                                <div class="row g-2 align-items-center mb-2">
                                                    <label class="col-4 small">Room Number</label>
                                                    <div class="col-8"><InputText @bind-Value="task.RoomNumber" class="form-control form-control-sm" /></div>
                                                </div>
                                                <div class="row g-2 align-items-center mb-2">
                                                    <label class="col-4 small">Asset ID</label>
                                                    <div class="col-8"><InputText @bind-Value="task.AssetCode" class="form-control form-control-sm" /></div>
                                                </div>
                                            </div>
                                            <div class="col-md-6 ps-3">
                                                <div class="row g-2 align-items-center mb-2">
                                                    <label class="col-4 small">Email</label>
                                                    <div class="col-8"><InputText @bind-Value="task.Email" class="form-control form-control-sm" readonly="@(task.ReporterProfileId.HasValue)" /></div>
                                                </div>
                                                <div class="row g-2 align-items-center mb-2">
                                                    <label class="col-4 small">Phone</label>
                                                    <div class="col-8"><InputText @bind-Value="task.PhoneNo" class="form-control form-control-sm" readonly="@(task.ReporterProfileId.HasValue)" /></div>
                                                </div>
                                                <div class="row g-2 align-items-center mb-2">
                                                    <label class="col-4 small">Department</label>
                                                    <div class="col-8">
                                                        <div class="input-group input-group-sm position-relative">
                                                            <input type="text" class="form-control form-control-sm" 
                                                                   @bind="task.Department" 
                                                                   @oninput="OnDepartmentInput" 
                                                                   @onfocusout="HideDepartmentSuggestionsDelayed"
                                                                   placeholder="Type or search..." />
                                                            <button type="button" class="btn btn-outline-secondary" @onclick="OpenDepartmentLookup">
                                                                <i class="bi bi-search"></i>
                                                            </button>
                                                            
                                                            @if (showDepartmentSuggestions && departmentSuggestions.Any())
                                                            {
                                                                <div class="autocomplete-suggestions shadow-sm border">
                                                                    @foreach (var d in departmentSuggestions)
                                                                    {
                                                                        <div class="suggestion-item p-2 border-bottom" @onclick="() => SelectDepartment(d)">
                                                                            <strong>@d.Code</strong> - @d.Name
                                                                        </div>
                                                                    }
                                                                </div>
                                                            }
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="row g-2 align-items-center mb-2">
                                                    <label class="col-4 small">Category</label>
                                                    <div class="col-8">
                                                        <div class="input-group input-group-sm position-relative">
                                                            <input type="text" class="form-control form-control-sm" 
                                                                   @bind="task.Category" 
                                                                   @oninput="OnCategoryInput" 
                                                                   @onfocusout="HideCategorySuggestionsDelayed"
                                                                   placeholder="Type or search..." />
                                                            <button type="button" class="btn btn-outline-secondary" @onclick="OpenCategoryLookup">
                                                                <i class="bi bi-search"></i>
                                                            </button>
                                                            
                                                            @if (showCategorySuggestions && categorySuggestions.Any())
                                                            {
                                                                <div class="autocomplete-suggestions shadow-sm border">
                                                                    @foreach (var c in categorySuggestions)
                                                                    {
                                                                        <div class="suggestion-item p-2 border-bottom" @onclick="() => SelectCategory(c)">
                                                                            <strong>@c.Code</strong> - @c.Description
                                                                        </div>
                                                                    }
                                                                </div>
                                                            }
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="row g-2 align-items-center mb-2">
                                                    <label class="col-4 small">Discipline</label>
                                                    <div class="col-8">
                                                        <div class="input-group input-group-sm position-relative">
                                                            <input type="text" class="form-control form-control-sm" 
                                                                   @bind="task.Discipline" 
                                                                   @oninput="OnDisciplineInput" 
                                                                   @onfocusout="HideDisciplineSuggestionsDelayed"
                                                                   placeholder="Type or search..." />
                                                            <button type="button" class="btn btn-outline-secondary" @onclick="OpenDisciplineLookup">
                                                                <i class="bi bi-search"></i>
                                                            </button>
                                                            
                                                            @if (showDisciplineSuggestions && disciplineSuggestions.Any())
                                                            {
                                                                <div class="autocomplete-suggestions shadow-sm border">
                                                                    @foreach (var d in disciplineSuggestions)
                                                                    {
                                                                        <div class="suggestion-item p-2 border-bottom" @onclick="() => SelectDiscipline(d)">
                                                                            <strong>@d.Code</strong> - @d.Name
                                                                        </div>
                                                                    }
                                                                </div>
                                                            }
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="row g-2 align-items-center mb-2">
                                                    <label class="col-4 small text-primary text-decoration-underline cursor-pointer" @onclick="OpenPriorityDetail">Priority</label>
                                                    <div class="col-8">
                                                        <div class="input-group input-group-sm position-relative">
                                                            <input type="text" class="form-control form-control-sm" 
                                                                   @bind="task.Priority" 
                                                                   @oninput="OnPriorityInput" 
                                                                   @onfocusout="HideSuggestionsDelayed"
                                                                   placeholder="Type or search..." />
                                                            <button type="button" class="btn btn-outline-secondary" @onclick="OpenPriorityLookup">
                                                                <i class="bi bi-search"></i>
                                                            </button>
                                                            
                                                            @if (showPrioritySuggestions && prioritySuggestions.Any())
                                                            {
                                                                <div class="autocomplete-suggestions shadow-sm border">
                                                                    @foreach (var p in prioritySuggestions)
                                                                    {
                                                                        <div class="suggestion-item p-2 border-bottom" @onclick="() => SelectPriority(p)">
                                                                            <strong>@p.Code</strong> - @p.Name
                                                                        </div>
                                                                    }
                                                                </div>
                                                            }
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="row g-2 align-items-center mb-2">
                                                    <label class="col-4 small">Contract</label>
                                                    <div class="col-8">
                                                        <div class="input-group input-group-sm position-relative">
                                                            <input type="text" class="form-control form-control-sm" 
                                                                   @bind="contractSearchTerm" 
                                                                   @oninput="OnContractInput" 
                                                                   @onfocusout="HideContractSuggestionsDelayed"
                                                                   placeholder="Search contract..." />
                                                            <button type="button" class="btn btn-outline-secondary" @onclick="OpenContractLookup">
                                                                <i class="bi bi-search"></i>
                                                            </button>
                                                            
                                                            @if (showContractSuggestions && contractSuggestions.Any())
                                                            {
                                                                <div class="autocomplete-suggestions shadow-sm border">
                                                                    @foreach (var c in contractSuggestions)
                                                                    {
                                                                        <div class="suggestion-item p-2 border-bottom" @onclick="() => SelectContract(c)">
                                                                            <strong>@c.Title</strong> <span class="text-muted small">(@c.Reference)</span>
                                                                        </div>
                                                                    }
                                                                </div>
                                                            }
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="row g-2 align-items-center mb-2" style="display: none;">
                                                    <label class="col-4 small @(isReactive ? "fw-bold" : "")">Progress (% complete)</label>
                                                    <div class="col-8">
                                                        @if (task.Id == 0 || (task.AssignedUserId == null && isAdmin))
                                                        {
                                                            <div class="p-2 border rounded bg-light text-muted uppercase fw-bold" style="font-size: 0.75rem;">
                                                                <i class="bi bi-info-circle me-1"></i> New Work Order
                                                            </div>
                                                        }
                                                        else
                                                        {
                                                            <div class="input-group input-group-sm position-relative">
                                                                <input type="text" class="form-control form-control-sm" 
                                                                       @bind="task.LevelOfCompletion" 
                                                                       @oninput="OnLocInput" 
                                                                       @onfocusout="HideLocSuggestionsDelayed"
                                                                       placeholder="Type or search..." />
                                                                <button type="button" class="btn btn-outline-secondary" @onclick="OpenLocLookup">
                                                                    <i class="bi bi-search"></i>
                                                                </button>
                                                                
                                                                @if (showLocSuggestions && locSuggestions.Any())
                                                                {
                                                                    <div class="autocomplete-suggestions shadow-sm border">
                                                                        @foreach (var l in locSuggestions)
                                                                        {
                                                                            <div class="suggestion-item p-2 border-bottom" @onclick="() => SelectLoc(l)">
                                                                                <strong>@l.Code</strong> - @l.Name
                                                                            </div>
                                                                        }
                                                                    </div>
                                                                }
                                                            </div>
                                                        }
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
"""

new_lines = lines[:200] + [new_left_blocks] + lines[429:]

# Also remove the AssetCode lying down below
# Need to find the exact line indices
asset_code_start = -1
for i, line in enumerate(new_lines):
    if '<label class="col-4 small">Asset Code</label>' in line:
        asset_code_start = i - 1
        break

if asset_code_start != -1:
    new_lines = new_lines[:asset_code_start] + new_lines[asset_code_start+4:]

with open('BlazorApp1/Components/Pages/TaskDetail.razor', 'w', encoding='utf-8') as f:
    f.writelines(new_lines)

print("Done")
