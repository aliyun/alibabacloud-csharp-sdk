// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hdr20170925.Models
{
    public class RemoveProtectionEntitiesFromGroupRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to enable deletion protection. Valid values: true and false.</para>
        /// </summary>
        [NameInMap("DeletionProtection")]
        [Validation(Required=false)]
        public bool? DeletionProtection { get; set; }

        /// <summary>
        /// <para>The protected instance IDs. Separate multiple IDs with commas. You can specify a maximum of 10 IDs.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pi-0000000000001</para>
        /// </summary>
        [NameInMap("EntityIds")]
        [Validation(Required=false)]
        public string EntityIds { get; set; }

        /// <summary>
        /// <para>The ID of the protection group.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pg-0000000000001</para>
        /// </summary>
        [NameInMap("GroupId")]
        [Validation(Required=false)]
        public string GroupId { get; set; }

    }

}
