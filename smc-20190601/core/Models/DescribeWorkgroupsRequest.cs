// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Smc20190601.Models
{
    public class DescribeWorkgroupsRequest : TeaModel {
        /// <summary>
        /// <para>The workgroup name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        /// <summary>
        /// <para>The page number of the workgroup list. Pages start from 1. Default value: 1.</para>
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

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        /// <summary>
        /// <para>The status of the workgroup. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>NotStarted: not started</description></item>
        /// <item><description>InProgress: in progress</description></item>
        /// <item><description>Cutover: in cutover</description></item>
        /// <item><description>Completed: completed</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>InProgress</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The tag array. Array length: 1 to 20. If the array contains multiple tag objects, the tag keys must be unique.</para>
        /// </summary>
        [NameInMap("Tag")]
        [Validation(Required=false)]
        public List<DescribeWorkgroupsRequestTag> Tag { get; set; }
        public class DescribeWorkgroupsRequestTag : TeaModel {
            /// <summary>
            /// <para>The tag key of the workgroup. The tag key can be up to 128 characters in length. If you specify this parameter, the value cannot be an empty string. The value cannot start with <c>aliyun</c> or <c>acs:</c>, and cannot contain <c>http://</c> or <c>https://</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>TestKey</para>
            /// </summary>
            [NameInMap("Key")]
            [Validation(Required=false)]
            public string Key { get; set; }

            /// <summary>
            /// <para>The tag value of the workgroup. The tag value can be up to 128 characters in length. If you specify this parameter, the value can be an empty string. The value cannot contain <c>http://</c> or <c>https://</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>TestValue</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

        /// <summary>
        /// <para>The list of workgroup IDs. You can specify up to 50 workgroup IDs.</para>
        /// </summary>
        [NameInMap("WorkgroupId")]
        [Validation(Required=false)]
        public List<string> WorkgroupId { get; set; }

    }

}
