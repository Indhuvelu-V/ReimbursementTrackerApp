using Microsoft.EntityFrameworkCore;
using ReimbursementTrackerApp.Contexts;
using ReimbursementTrackerApp.Interfaces;
using ReimbursementTrackerApp.Models.DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class PolicyService : IPolicyService
{
    private readonly ReimbursementContext _context;

    public PolicyService(ReimbursementContext context)
    {
        _context = context;
    }

    // =====================================================
    // 🔹 Get All Policies
    // =====================================================
    public async Task<IEnumerable<CreatePolicyResponseDto>> GetAllPoliciesAsync()
    {
        try
        {
            return await _context.Policies
                .Select(p => new CreatePolicyResponseDto
                {
                    PolicyId = p.PolicyId,
                    CategoryId = p.CategoryId,
                    //MaxAmount = p.MaxAmount,
                    Description = p.Description,
                    CategoryName=p.CategoryName
                })
                .ToListAsync();
        }
        catch (DbUpdateException dbEx)
        {
            throw new Exception("Database error while fetching policies.", dbEx);
        }
        catch (Exception ex)
        {
            throw new Exception("Unexpected error while fetching policies.", ex);
        }
    }
}