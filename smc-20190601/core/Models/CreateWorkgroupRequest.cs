// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Smc20190601.Models
{
    public class CreateWorkgroupRequest : TeaModel {
        /// <summary>
        /// <para>Ensures the idempotence of the request. You can generate a value of up to 64 ASCII characters on the client and assign the value to ClientToken to ensure the idempotence of retried requests. For more information, see <a href="https://help.aliyun.com/document_detail/25693.html">How to ensure idempotence</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123e4567-e89b-12d3-a456-426655440000</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The description of the workgroup. The description must be 2 to 256 characters in length and cannot start with <c>http://</c> or <c>https://</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The name of the workgroup. The name must meet the following requirements:</para>
        /// <list type="bullet">
        /// <item><description>The workgroup name must be unique.</description></item>
        /// <item><description>The name must be 2 to 64 characters in length, and can contain letters, digits, half-width colons (:), periods (.), underscores (_), and hyphens (-). It must start with a letter or a Chinese character and cannot start with <c>http://</c> or <c>https://</c>.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>testWorkgroupName</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        /// <summary>
        /// <para>The tags. Array length: 1 to 20. If the array contains multiple tag objects, the tag keys must be unique.</para>
        /// </summary>
        [NameInMap("Tag")]
        [Validation(Required=false)]
        public List<CreateWorkgroupRequestTag> Tag { get; set; }
        public class CreateWorkgroupRequestTag : TeaModel {
            /// <summary>
            /// <para>The tag key of the workgroup. The tag key can be up to 128 characters in length. If you specify this parameter, it cannot be an empty string. It cannot start with <c>aliyun</c> or <c>acs:</c> and cannot contain <c>http://</c> or <c>https://</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>TestKey</para>
            /// </summary>
            [NameInMap("Key")]
            [Validation(Required=false)]
            public string Key { get; set; }

            /// <summary>
            /// <para>The tag value of the workgroup. The tag value can be up to 128 characters in length. If you specify this parameter, it can be an empty string but cannot contain <c>http://</c> or <c>https://</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>TestValue</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

    }

}
