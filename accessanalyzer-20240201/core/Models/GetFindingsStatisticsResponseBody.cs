// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AccessAnalyzer20240201.Models
{
    public class GetFindingsStatisticsResponseBody : TeaModel {
        /// <summary>
        /// <para>The statistics details of the findings.</para>
        /// </summary>
        [NameInMap("FindingsStatistics")]
        [Validation(Required=false)]
        public GetFindingsStatisticsResponseBodyFindingsStatistics FindingsStatistics { get; set; }
        public class GetFindingsStatisticsResponseBodyFindingsStatistics : TeaModel {
            /// <summary>
            /// <para>The statistics information of analysis results for the ExternalAccess analyzer.</para>
            /// </summary>
            [NameInMap("ExternalAccessFindingsStatistics")]
            [Validation(Required=false)]
            public GetFindingsStatisticsResponseBodyFindingsStatisticsExternalAccessFindingsStatistics ExternalAccessFindingsStatistics { get; set; }
            public class GetFindingsStatisticsResponseBodyFindingsStatisticsExternalAccessFindingsStatistics : TeaModel {
                /// <summary>
                /// <para>The statistics information of analysis results for each resource type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;ACS::RAM::Role&quot;:{&quot;TotalActiveCrossAccount&quot;:10,&quot;TotalActivePublic&quot;:5}}</para>
                /// </summary>
                [NameInMap("ResourceTypeStatistics")]
                [Validation(Required=false)]
                public Dictionary<string, FindingsStatisticsExternalAccessFindingsStatisticsResourceTypeStatisticsValue> ResourceTypeStatistics { get; set; }

                /// <summary>
                /// <para>The total number of active findings.</para>
                /// 
                /// <b>Example:</b>
                /// <para>100</para>
                /// </summary>
                [NameInMap("TotalActiveFindings")]
                [Validation(Required=false)]
                public long? TotalActiveFindings { get; set; }

                /// <summary>
                /// <para>The total number of archived findings.</para>
                /// 
                /// <b>Example:</b>
                /// <para>50</para>
                /// </summary>
                [NameInMap("TotalArchivedFindings")]
                [Validation(Required=false)]
                public long? TotalArchivedFindings { get; set; }

                /// <summary>
                /// <para>The total number of resolved findings.</para>
                /// 
                /// <b>Example:</b>
                /// <para>400</para>
                /// </summary>
                [NameInMap("TotalResolvedFindings")]
                [Validation(Required=false)]
                public long? TotalResolvedFindings { get; set; }

            }

            /// <summary>
            /// <para>The statistics information of analysis results for the OverPrivileged analyzer.</para>
            /// </summary>
            [NameInMap("OverPrivilegedFindingsStatistics")]
            [Validation(Required=false)]
            public GetFindingsStatisticsResponseBodyFindingsStatisticsOverPrivilegedFindingsStatistics OverPrivilegedFindingsStatistics { get; set; }
            public class GetFindingsStatisticsResponseBodyFindingsStatisticsOverPrivilegedFindingsStatistics : TeaModel {
                /// <summary>
                /// <para>The list of over-privileged finding types and their counts.</para>
                /// </summary>
                [NameInMap("OverPrivilegedTypeStatistics")]
                [Validation(Required=false)]
                public List<GetFindingsStatisticsResponseBodyFindingsStatisticsOverPrivilegedFindingsStatisticsOverPrivilegedTypeStatistics> OverPrivilegedTypeStatistics { get; set; }
                public class GetFindingsStatisticsResponseBodyFindingsStatisticsOverPrivilegedFindingsStatisticsOverPrivilegedTypeStatistics : TeaModel {
                    /// <summary>
                    /// <para>The number of active findings for the type.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10</para>
                    /// </summary>
                    [NameInMap("ActiveFindingsCount")]
                    [Validation(Required=false)]
                    public long? ActiveFindingsCount { get; set; }

                    /// <summary>
                    /// <para>The over-privileged finding type.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>SuperUser</para>
                    /// </summary>
                    [NameInMap("OverPrivilegedType")]
                    [Validation(Required=false)]
                    public string OverPrivilegedType { get; set; }

                }

                /// <summary>
                /// <para>The information about the top 10 Alibaba Cloud accounts with the most active findings. This parameter is returned only when the scope is set to RD. If the scope is set to Account, an empty value is returned.</para>
                /// </summary>
                [NameInMap("TopAccounts")]
                [Validation(Required=false)]
                public List<GetFindingsStatisticsResponseBodyFindingsStatisticsOverPrivilegedFindingsStatisticsTopAccounts> TopAccounts { get; set; }
                public class GetFindingsStatisticsResponseBodyFindingsStatisticsOverPrivilegedFindingsStatisticsTopAccounts : TeaModel {
                    /// <summary>
                    /// <para>The ID of the Alibaba Cloud account.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>123456789012345</para>
                    /// </summary>
                    [NameInMap("AccountId")]
                    [Validation(Required=false)]
                    public string AccountId { get; set; }

                    /// <summary>
                    /// <para>The number of active findings for the account.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>30</para>
                    /// </summary>
                    [NameInMap("ActiveFindingsCount")]
                    [Validation(Required=false)]
                    public long? ActiveFindingsCount { get; set; }

                    /// <summary>
                    /// <para>The number of active findings for each finding type.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>{&quot;SuperUser&quot;:10,&quot;SuperRole&quot;:3}</para>
                    /// </summary>
                    [NameInMap("Details")]
                    [Validation(Required=false)]
                    public Dictionary<string, long?> Details { get; set; }

                }

                /// <summary>
                /// <para>The total number of active findings.</para>
                /// 
                /// <b>Example:</b>
                /// <para>100</para>
                /// </summary>
                [NameInMap("TotalActiveFindings")]
                [Validation(Required=false)]
                public long? TotalActiveFindings { get; set; }

                /// <summary>
                /// <para>The total number of archived findings.</para>
                /// 
                /// <b>Example:</b>
                /// <para>50</para>
                /// </summary>
                [NameInMap("TotalArchivedFindings")]
                [Validation(Required=false)]
                public long? TotalArchivedFindings { get; set; }

                /// <summary>
                /// <para>The total number of resolved findings.</para>
                /// 
                /// <b>Example:</b>
                /// <para>400</para>
                /// </summary>
                [NameInMap("TotalResolvedFindings")]
                [Validation(Required=false)]
                public long? TotalResolvedFindings { get; set; }

            }

        }

        /// <summary>
        /// <para>The last update time of the statistics. The time is in ISO 8601 format and in the UTC time zone.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2024-03-01T10:00:00Z</para>
        /// </summary>
        [NameInMap("LastUpdatedTime")]
        [Validation(Required=false)]
        public string LastUpdatedTime { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A1B2C3D4-E5F6-7890-ABCD-EF1234567890</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
