// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Adb20211201.Models
{
    public class CreateLakeStorageShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The client token for idempotency. If the same token is used for requests with different parameters, the IdempotentParameterMismatch error is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>b2cd****3efg</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The instance ID of the ADB instance to which the lake storage is attached.</para>
        /// 
        /// <b>Example:</b>
        /// <para>amv-******</para>
        /// </summary>
        [NameInMap("DBClusterId")]
        [Validation(Required=false)]
        public string DBClusterId { get; set; }

        /// <summary>
        /// <para>The description of the lake storage.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>When you create a lake storage, permissions are automatically granted to the Resource Access Management (RAM) users and the Alibaba Cloud account that perform the operation. You can use this parameter to increase additional authorizations for the Alibaba Cloud account.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;Account&quot;:&quot;1234567890123456&quot;,&quot;Read&quot;:true,&quot;Type&quot;:&quot;CUSTOMER&quot;,&quot;Write&quot;:true}]</para>
        /// </summary>
        [NameInMap("Permissions")]
        [Validation(Required=false)]
        public string PermissionsShrink { get; set; }

        /// <summary>
        /// <para>RegionId</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

    }

}
