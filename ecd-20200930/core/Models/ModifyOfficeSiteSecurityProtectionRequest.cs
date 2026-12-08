// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ecd20200930.Models
{
    public class ModifyOfficeSiteSecurityProtectionRequest : TeaModel {
        /// <summary>
        /// <para>The list of office network IDs.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("OfficeSiteIds")]
        [Validation(Required=false)]
        public List<string> OfficeSiteIds { get; set; }

        /// <summary>
        /// <para>The Network Security Protection Settings for the office network.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SASE</para>
        /// </summary>
        [NameInMap("SecurityProtection")]
        [Validation(Required=false)]
        public string SecurityProtection { get; set; }

    }

}
