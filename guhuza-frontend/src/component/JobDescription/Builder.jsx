import { useState } from 'react';
import { Sparkles, MapPin, Clock, Briefcase, DollarSign, Loader2, RefreshCw } from 'lucide-react';
import axios from '../../api/axios';

const Builder = ({ onGenerate }) => {
  const [formData, setFormData] = useState({
    jobTitle: '',
    location: '',
    workType: 'Onsite',
    employmentType: 'Full-time',
    industry: '',
    responsibilities: '',
    skills: '',
    salaryRange: '',
    additionalNotes: ''
  });
const [loading, setLoading] = useState(false);
  const [error, setError] = useState('');

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError('');
    setLoading(true);

    try {
      const response = await axios.post('/jobdescription/generate', formData);
      onGenerate(response.data.jobDescription);
    } catch (err) {
      setError(err.response?.data?.error || 'Failed to generate job description');
    } finally {
      setLoading(false);
    }
  };

  const handleRegenerate = async () => {
    setError('');
    setLoading(true);

    try {
      const response = await axios.post('/jobdescription/regenerate', formData);
      onGenerate(response.data.jobDescription);
    } catch (err) {
      setError(err.response?.data?.error || 'Failed to regenerate job description');
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="space-y-8">
      <div>
        <h2 className="text-3xl font-bold text-gray-800 mb-2">Smart Job Description Builder</h2>
        <p className="text-gray-600">Don't have a job description? No problem! Fill in the form below and we'll generate an optimized JD for you.</p>
      </div>

      {error && (
        <div className="p-4 bg-red-100 border border-red-300 text-red-700 rounded-lg">
          {error}
        </div>
      )}

      <form onSubmit={handleSubmit} className="space-y-6">
        <div className="card">
          <div className="grid md:grid-cols-2 gap-6">
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-2">
                Job Title *
              </label>
              <input
                type="text"
                value={formData.jobTitle}
                onChange={(e) => setFormData({...formData, jobTitle: e.target.value})}
                className="input"
                placeholder="e.g., Senior Software Engineer"
                required
              />
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-2 flex items-center gap-2">
                <MapPin className="w-4 h-4" />
                Location *
              </label>
              <input
                type="text"
                value={formData.location}
                onChange={(e) => setFormData({...formData, location: e.target.value})}
                className="input"
                placeholder="e.g., Toronto, ON"
                required
              />
            </div>
          </div>

          <div className="grid md:grid-cols-3 gap-6 mt-6">
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-2 flex items-center gap-2">
                <Clock className="w-4 h-4" />
                Work Type *
              </label>
              <select
                value={formData.workType}
                onChange={(e) => setFormData({...formData, workType: e.target.value})}
                className="input"
              >
                <option>Onsite</option>
                <option>Remote</option>
                <option>Hybrid</option>
              </select>
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-2 flex items-center gap-2">
                <Briefcase className="w-4 h-4" />
                Employment Type *
              </label>
              <select
                value={formData.employmentType}
                onChange={(e) => setFormData({...formData, employmentType: e.target.value})}
                className="input"
              >
                <option>Full-time</option>
                <option>Part-time</option>
                <option>Contract</option>
                <option>Internship</option>
              </select>
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-2">
                Industry / Function *
              </label>
              <input
                type="text"
                value={formData.industry}
                onChange={(e) => setFormData({...formData, industry: e.target.value})}
                className="input"
                placeholder="e.g., Technology, Healthcare"
                required
              />
            </div>
          </div>
        </div>

        <div className="card">
          <label className="block text-sm font-medium text-gray-700 mb-2">
            Key Responsibilities (Optional)
          </label>
          <textarea
            value={formData.responsibilities}
            onChange={(e) => setFormData({...formData, responsibilities: e.target.value})}
            className="input h-32 resize-none"
            placeholder="List the main responsibilities for this role (leave blank for AI to generate)..."
          />
          <p className="text-xs text-gray-500 mt-1">Tip: Leave blank and AI will suggest responsibilities based on the job title</p>
        </div>

        <div className="card">
          <label className="block text-sm font-medium text-gray-700 mb-2">
            Required Skills / Qualifications (Optional)
          </label>
          <textarea
            value={formData.skills}
            onChange={(e) => setFormData({...formData, skills: e.target.value})}
            className="input h-32 resize-none"
            placeholder="List required skills, education, and experience (leave blank for AI suggestions)..."
          />
        </div>

        <div className="card">
          <label className="block text-sm font-medium text-gray-700 mb-2 flex items-center gap-2">
            <DollarSign className="w-4 h-4" />
            Salary Range (Optional)
          </label>
          <input
            type="text"
            value={formData.salaryRange}
            onChange={(e) => setFormData({...formData, salaryRange: e.target.value})}
            className="input"
            placeholder="e.g., $80,000 - $110,000 CAD"
          />
        </div>

        <div className="card">
          <label className="block text-sm font-medium text-gray-700 mb-2">
            Additional Notes (Optional)
          </label>
          <textarea
            value={formData.additionalNotes}
            onChange={(e) => setFormData({...formData, additionalNotes: e.target.value})}
            className="input h-24 resize-none"
            placeholder="Any other details about the role, company culture, travel requirements, etc..."
          />
        </div>

        <div className="flex gap-3">
          <button
            type="submit"
            disabled={!formData.jobTitle || !formData.location || !formData.industry || loading}
            className="btn btn-primary flex-1 flex items-center justify-center gap-2"
          >
            {loading ? (
              <>
                <Loader2 className="w-5 h-5 animate-spin" />
                Generating Job Description...
              </>
            ) : (
              <>
                <Sparkles className="w-5 h-5" />
                Generate Job Description
              </>
            )}
          </button>
          
          <button
            type="button"
            onClick={handleRegenerate}
            disabled={!formData.jobTitle || !formData.location || !formData.industry || loading}
            className="btn bg-purple-600 text-white hover:bg-purple-700 flex items-center gap-2"
            title="Generate alternative version"
          >
            <RefreshCw className="w-5 h-5" />
            <span className="hidden sm:inline">Regenerate</span>
          </button>
        </div>
      </form>
    </div>
  );
};

export default Builder;