// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ons20190214.Models
{
    public class OnsGroupListRequest : TeaModel {
        /// <summary>
        /// <para>The group ID used for fuzzy match. If you do not specify this parameter, all group IDs are queried.</para>
        /// <para>If you enter GID_ABC, a fuzzy match is performed by using prefix and suffix matching. All group IDs that contain *GID_ABC* are returned, such as GID_test_GID_ABC_123 and GID_ABC_356.</para>
        /// 
        /// <b>Example:</b>
        /// <para>GID_test_group_id</para>
        /// </summary>
        [NameInMap("GroupId")]
        [Validation(Required=false)]
        public string GroupId { get; set; }

        /// <summary>
        /// <para>The protocol applicable to the queried group IDs. Group IDs for the TCP protocol and the HTTP protocol cannot be shared and must be created separately. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>tcp</b>: the default value. This value indicates that the group ID is applicable only to message sending and receiving over the TCP protocol.</description></item>
        /// <item><description><b>http</b>: This value indicates that the group ID is applicable only to message sending and receiving over the HTTP protocol.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>tcp</para>
        /// </summary>
        [NameInMap("GroupType")]
        [Validation(Required=false)]
        public string GroupType { get; set; }

        /// <summary>
        /// <para>The instance ID corresponding to the group ID for which you want to retrieve the resources.</para>
        /// 
        /// <b>Example:</b>
        /// <para>MQ_INST_111111111111_DOxxxxxx</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The maximum number of entries per page. Valid values: 1 to 1000. If you do not specify this parameter, pagination is not applied and all data is returned for compatibility with earlier API versions. If you specify this parameter, pagination is applied.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The NextToken returned from the previous call. Do not specify this parameter for the first query. You must specify this parameter together with MaxResults. If you specify only this parameter, a parameter error is reported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>FFmyTO70tTpLG6I3FmYAXG****</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The list of tags bound to the group IDs. The list can contain up to 20 elements.</para>
        /// </summary>
        [NameInMap("Tag")]
        [Validation(Required=false)]
        public List<OnsGroupListRequestTag> Tag { get; set; }
        public class OnsGroupListRequestTag : TeaModel {
            /// <summary>
            /// <para>The tag key of the group ID. You must specify both <b>Key</b> and <b>Value</b> or leave both empty. If you specify both, the system filters group IDs based on the tag. If you leave both empty, all group IDs are queried.</para>
            /// <list type="bullet">
            /// <item><description>If you specify this parameter, the value cannot be an empty string.</description></item>
            /// <item><description>The value can be up to 128 characters in length. It cannot start with <c>aliyun</c> or <c>acs:</c>, and cannot contain <c>http://</c> or <c>https://</c>.</description></item>
            /// </list>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>CartService</para>
            /// </summary>
            [NameInMap("Key")]
            [Validation(Required=false)]
            public string Key { get; set; }

            /// <summary>
            /// <para>The tag value of the group ID. You must specify both <b>Key</b> and <b>Value</b> or leave both empty. If you specify both, the system filters group IDs based on the tag. If you leave both empty, all group IDs are queried.</para>
            /// <list type="bullet">
            /// <item><description>If you specify this parameter, the value can be an empty string.</description></item>
            /// <item><description>The value can be up to 128 characters in length. It cannot start with <c>aliyun</c> or <c>acs:</c>, and cannot contain <c>http://</c> or <c>https://</c>.</description></item>
            /// </list>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ServiceA</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

    }

}
