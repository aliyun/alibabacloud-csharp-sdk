// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ons20190214.Models
{
    public class OnsInstanceInServiceListRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to return resource statistics information, including the number of topics and the number of consumer groups in the instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("NeedResourceInfo")]
        [Validation(Required=false)]
        public bool? NeedResourceInfo { get; set; }

        /// <summary>
        /// <para>The list of tags bound to the instances. The list can contain a maximum of 20 elements.</para>
        /// </summary>
        [NameInMap("Tag")]
        [Validation(Required=false)]
        public List<OnsInstanceInServiceListRequestTag> Tag { get; set; }
        public class OnsInstanceInServiceListRequestTag : TeaModel {
            /// <summary>
            /// <para>The tag key of the instance. <b>Key</b> and <b>Value</b> must be both specified or both left empty. If both are specified, instances are filtered based on the tag. If neither is specified, all instances are queried.</para>
            /// <list type="bullet">
            /// <item><description>If this value is specified, it cannot be an empty string.</description></item>
            /// <item><description>The value can be up to 128 characters in length. It cannot start with <c>aliyun</c> or <c>acs:</c>, and cannot contain <c>http://</c> or <c>https://</c>.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>CartService</para>
            /// </summary>
            [NameInMap("Key")]
            [Validation(Required=false)]
            public string Key { get; set; }

            /// <summary>
            /// <para>The tag value of the resource. <b>Key</b> and <b>Value</b> must be both specified or both left empty. If both are specified, instances are filtered based on the tag. If neither is specified, all instances are queried.</para>
            /// <list type="bullet">
            /// <item><description>If this value is specified, it can be an empty string.</description></item>
            /// <item><description>The value can be up to 128 characters in length. It cannot start with <c>aliyun</c> or <c>acs:</c>, and cannot contain <c>http://</c> or <c>https://</c>.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>SericeA</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

    }

}
