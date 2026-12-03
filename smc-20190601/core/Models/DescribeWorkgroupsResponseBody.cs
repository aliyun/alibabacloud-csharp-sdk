// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Smc20190601.Models
{
    public class DescribeWorkgroupsResponseBody : TeaModel {
        /// <summary>
        /// <para>The page number of the workgroup list.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries per page for a paged query. Maximum value: 50. Default value: 10.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2D69A58F-345C-4FDE-88E4-BF518948****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of workgroups.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

        [NameInMap("Workgroups")]
        [Validation(Required=false)]
        public DescribeWorkgroupsResponseBodyWorkgroups Workgroups { get; set; }
        public class DescribeWorkgroupsResponseBodyWorkgroups : TeaModel {
            [NameInMap("Workgroup")]
            [Validation(Required=false)]
            public List<DescribeWorkgroupsResponseBodyWorkgroupsWorkgroup> Workgroup { get; set; }
            public class DescribeWorkgroupsResponseBodyWorkgroupsWorkgroup : TeaModel {
                [NameInMap("Description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                [NameInMap("Status")]
                [Validation(Required=false)]
                public string Status { get; set; }

                [NameInMap("Tags")]
                [Validation(Required=false)]
                public DescribeWorkgroupsResponseBodyWorkgroupsWorkgroupTags Tags { get; set; }
                public class DescribeWorkgroupsResponseBodyWorkgroupsWorkgroupTags : TeaModel {
                    [NameInMap("Tag")]
                    [Validation(Required=false)]
                    public List<DescribeWorkgroupsResponseBodyWorkgroupsWorkgroupTagsTag> Tag { get; set; }
                    public class DescribeWorkgroupsResponseBodyWorkgroupsWorkgroupTagsTag : TeaModel {
                        [NameInMap("Key")]
                        [Validation(Required=false)]
                        public string Key { get; set; }

                        [NameInMap("Value")]
                        [Validation(Required=false)]
                        public string Value { get; set; }

                    }

                }

                [NameInMap("Warnings")]
                [Validation(Required=false)]
                public DescribeWorkgroupsResponseBodyWorkgroupsWorkgroupWarnings Warnings { get; set; }
                public class DescribeWorkgroupsResponseBodyWorkgroupsWorkgroupWarnings : TeaModel {
                    [NameInMap("Warning")]
                    [Validation(Required=false)]
                    public List<DescribeWorkgroupsResponseBodyWorkgroupsWorkgroupWarningsWarning> Warning { get; set; }
                    public class DescribeWorkgroupsResponseBodyWorkgroupsWorkgroupWarningsWarning : TeaModel {
                        [NameInMap("SourceIds")]
                        [Validation(Required=false)]
                        public DescribeWorkgroupsResponseBodyWorkgroupsWorkgroupWarningsWarningSourceIds SourceIds { get; set; }
                        public class DescribeWorkgroupsResponseBodyWorkgroupsWorkgroupWarningsWarningSourceIds : TeaModel {
                            [NameInMap("SourceId")]
                            [Validation(Required=false)]
                            public List<string> SourceId { get; set; }

                        }

                        [NameInMap("WarningType")]
                        [Validation(Required=false)]
                        public string WarningType { get; set; }

                    }

                }

                [NameInMap("WorkgroupId")]
                [Validation(Required=false)]
                public string WorkgroupId { get; set; }

            }

        }

    }

}
