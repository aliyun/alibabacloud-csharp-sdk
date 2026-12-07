// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ons20190214.Models
{
    public class OnsTopicListRequest : TeaModel {
        /// <summary>
        /// <para>The instance ID corresponding to the topic list to retrieve.</para>
        /// 
        /// <b>Example:</b>
        /// <para>MQ_INST_188077086902****_BXSuW61e</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The maximum number of entries to return on each page. Valid values: 1 to 1000. If you do not specify this parameter, all data is returned without pagination, which is compatible with legacy calls. If you specify this parameter, pagination is enabled.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The next token returned from the previous call. Do not specify this parameter for the first query. This parameter must be specified together with MaxResults. If you specify only this parameter, a parameter error is reported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>FFmyTO70tTpLG6I3FmYAXG****</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The list of tags bound to the topics. The list can contain a maximum of 20 elements.</para>
        /// </summary>
        [NameInMap("Tag")]
        [Validation(Required=false)]
        public List<OnsTopicListRequestTag> Tag { get; set; }
        public class OnsTopicListRequestTag : TeaModel {
            /// <summary>
            /// <para>The tag key of the topic. <b>Key</b> and <b>Value</b> must be both specified or both left empty. If both are specified, topics are filtered based on the tag. If neither is specified, all topics are queried.</para>
            /// <list type="bullet">
            /// <item><description>If this parameter is specified, the value cannot be an empty string.</description></item>
            /// <item><description>The value can be up to 128 characters in length, and cannot start with <c>aliyun</c> or <c>acs:</c>, or contain <c>http://</c> or <c>https://</c>.</description></item>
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
            /// <para>The tag value of the topic. <b>Key</b> and <b>Value</b> must be both specified or both left empty. If both are specified, topics are filtered based on the tag. If neither is specified, all topics are queried.</para>
            /// <list type="bullet">
            /// <item><description>If this parameter is specified, the value can be an empty string.</description></item>
            /// <item><description>The value can be up to 128 characters in length, and cannot start with <c>aliyun</c> or <c>acs:</c>, or contain <c>http://</c> or <c>https://</c>.</description></item>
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

        /// <summary>
        /// <para>Specifies the topic to query. If this parameter is not specified, all topics are queried.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("Topic")]
        [Validation(Required=false)]
        public string Topic { get; set; }

    }

}
