// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Imm20200930.Models
{
    public class RegionType : TeaModel {
        /// <summary>
        /// <para>The region name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>China North 2 (Beijing)</para>
        /// </summary>
        [NameInMap("LocalName")]
        [Validation(Required=false)]
        public string LocalName { get; set; }

        /// <summary>
        /// <para>The region ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-beijing</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

    }

}
