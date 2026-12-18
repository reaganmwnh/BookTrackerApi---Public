

using BookTracker.Services.Internal;
using System.Diagnostics.CodeAnalysis;

namespace BookTracker.Tests.Unit
{
    public class TagNamesTest
    {
        [Theory, MemberData(nameof(TagLists))]
        public void NormalizeTagNames(List<string> LikeTags, List<string> DislikeTags, Dictionary<string, bool> expected)
        {
            Assert.Equal(expected, TagNames.DesiredTags(LikeTags, DislikeTags));
        }

        public static TheoryData<List<string>, List<string>, Dictionary<string, bool>> TagLists => new()
        {
            { ["fantasy"], ["horror"],
                new Dictionary<string, bool>{
                    ["fantasy"] =  true, 
                    ["horror"] = false
                }
            },
            { ["FaNTaSy"], ["HORROR"],
                new Dictionary<string, bool>{
                    ["fantasy"] =  true,
                    ["horror"] = false
                }
            },
            { [" FaNTaSy "], ["HORROR  "],
                new Dictionary<string, bool>{
                    ["fantasy"] =  true,
                    ["horror"] = false
                }
            },
            { [" FaNTaSy "], ["HORROR  ", "fantasy"],
                new Dictionary<string, bool>{
                    ["fantasy"] =  true,
                    ["horror"] = false
                }
            },
            { [" FaNTaSy "], ["HORROR  ", "fantasy", " fantasy    "],
                new Dictionary<string, bool>{
                    ["fantasy"] =  true,
                    ["horror"] = false
                }
            },
            { [" FaNTaSy "], ["HORROR  ", "", "     "],
                new Dictionary<string, bool>{
                    ["fantasy"] =  true,
                    ["horror"] = false
                }
            },
        };
    }
}
