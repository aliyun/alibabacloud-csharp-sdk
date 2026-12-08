// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sophonsoar20220728.Models
{
    public class DescribeGroupProductionsResponseBody : TeaModel {
        /// <summary>
        /// <para>The result dataset returned.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public List<DescribeGroupProductionsResponseBodyData> Data { get; set; }
        public class DescribeGroupProductionsResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The cloud product name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Database</para>
            /// </summary>
            [NameInMap("GroupName")]
            [Validation(Required=false)]
            public string GroupName { get; set; }

            /// <summary>
            /// <para>The collection of product information.</para>
            /// </summary>
            [NameInMap("Productions")]
            [Validation(Required=false)]
            public List<DescribeGroupProductionsResponseBodyDataProductions> Productions { get; set; }
            public class DescribeGroupProductionsResponseBodyDataProductions : TeaModel {
                /// <summary>
                /// <para>The cloud product code.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Rds</para>
                /// </summary>
                [NameInMap("Code")]
                [Validation(Required=false)]
                public string Code { get; set; }

                /// <summary>
                /// <para>The default request domain name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>rds.aliyuncs.com</para>
                /// </summary>
                [NameInMap("DefaultDomain")]
                [Validation(Required=false)]
                public string DefaultDomain { get; set; }

                /// <summary>
                /// <para>The default version.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2014-08-15</para>
                /// </summary>
                [NameInMap("DefaultVersion")]
                [Validation(Required=false)]
                public string DefaultVersion { get; set; }

                /// <summary>
                /// <para>The description of the cloud product.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Cloud Database</para>
                /// </summary>
                [NameInMap("Description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>All domain names.</para>
                /// </summary>
                [NameInMap("FullDomains")]
                [Validation(Required=false)]
                public List<string> FullDomains { get; set; }

                /// <summary>
                /// <para>The group name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Cloud Database</para>
                /// </summary>
                [NameInMap("Group")]
                [Validation(Required=false)]
                public string Group { get; set; }

                /// <summary>
                /// <para>The cloud product name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ApsaraDB RDS</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The RAM policy collection of the product.</para>
                /// </summary>
                [NameInMap("PolicyList")]
                [Validation(Required=false)]
                public List<DescribeGroupProductionsResponseBodyDataProductionsPolicyList> PolicyList { get; set; }
                public class DescribeGroupProductionsResponseBodyDataProductionsPolicyList : TeaModel {
                    /// <summary>
                    /// <para>The RAM policy name.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>AliyunRAMReadOnlyAccess</para>
                    /// </summary>
                    [NameInMap("PolicyName")]
                    [Validation(Required=false)]
                    public string PolicyName { get; set; }

                    /// <summary>
                    /// <para>The RAM policy type. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>Full permissions</description></item>
                    /// <item><description>Read-only permissions</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Read-only permissions</para>
                    /// </summary>
                    [NameInMap("Type")]
                    [Validation(Required=false)]
                    public string Type { get; set; }

                }

                /// <summary>
                /// <para>The RAM code of the POP service to which the resource belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>rds</para>
                /// </summary>
                [NameInMap("RamCode")]
                [Validation(Required=false)]
                public string RamCode { get; set; }

                /// <summary>
                /// <para>The short name of the cloud product.</para>
                /// 
                /// <b>Example:</b>
                /// <para>RDS</para>
                /// </summary>
                [NameInMap("ShortName")]
                [Validation(Required=false)]
                public string ShortName { get; set; }

                /// <summary>
                /// <para>The information source of the product.</para>
                /// 
                /// <b>Example:</b>
                /// <para>next</para>
                /// </summary>
                [NameInMap("Source")]
                [Validation(Required=false)]
                public string Source { get; set; }

                /// <summary>
                /// <para>The collection of API versions.</para>
                /// </summary>
                [NameInMap("Versions")]
                [Validation(Required=false)]
                public List<string> Versions { get; set; }

            }

        }

        /// <summary>
        /// <para>The pagination information.</para>
        /// </summary>
        [NameInMap("Page")]
        [Validation(Required=false)]
        public DescribeGroupProductionsResponseBodyPage Page { get; set; }
        public class DescribeGroupProductionsResponseBodyPage : TeaModel {
            /// <summary>
            /// <para>The page number of the current page in a paginated query.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("PageNumber")]
            [Validation(Required=false)]
            public int? PageNumber { get; set; }

            /// <summary>
            /// <para>The number of entries per page in a paginated query.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("PageSize")]
            [Validation(Required=false)]
            public int? PageSize { get; set; }

            /// <summary>
            /// <para>The total number of entries returned.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100</para>
            /// </summary>
            [NameInMap("TotalCount")]
            [Validation(Required=false)]
            public int? TotalCount { get; set; }

        }

        /// <summary>
        /// <para>The request ID generated by Alibaba Cloud for this request. You can use it to troubleshoot and locate issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>358E012F-B516-599D-9Exxx-A1A361CDE615</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
