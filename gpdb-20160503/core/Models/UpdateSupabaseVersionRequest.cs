// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Gpdb20160503.Models
{
    public class UpdateSupabaseVersionRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to enable schema multi-tenant mode. Set the value to true to enable multi-tenant mode for an existing single-tenant instance. If you do not specify this parameter, the original version upgrade behavior is retained. Multi-tenant mode cannot be disabled for instances where it is already enabled.</para>
        /// </summary>
        [NameInMap("EnableMultiTenant")]
        [Validation(Required=false)]
        public bool? EnableMultiTenant { get; set; }

        /// <summary>
        /// <para>The target minor version. You can query the supported upgrade versions for the current project by calling GetSupabaseUpdateVersion.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20240731</para>
        /// </summary>
        [NameInMap("MinorVersion")]
        [Validation(Required=false)]
        public string MinorVersion { get; set; }

        /// <summary>
        /// <para>The ID of the Supabase project.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>spb-xxxx</para>
        /// </summary>
        [NameInMap("ProjectId")]
        [Validation(Required=false)]
        public string ProjectId { get; set; }

        /// <summary>
        /// <para>The region ID. It specifies the region for the query or operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

    }

}
