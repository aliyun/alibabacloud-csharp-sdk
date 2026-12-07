// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Wyota20210420.Models
{
    public class ModifySdnNameRequest : TeaModel {
        /// <summary>
        /// <para>The name of the virtual leased line.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Demo office leased line</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The ID of the workspace.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou+dir-363353****</para>
        /// </summary>
        [NameInMap("OfficeSiteId")]
        [Validation(Required=false)]
        public string OfficeSiteId { get; set; }

        /// <summary>
        /// <para>The region of the workspace.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("OfficeSiteRegion")]
        [Validation(Required=false)]
        public string OfficeSiteRegion { get; set; }

        /// <summary>
        /// <para>The ID of the virtual leased line.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sdn-bp103****</para>
        /// </summary>
        [NameInMap("SdnId")]
        [Validation(Required=false)]
        public string SdnId { get; set; }

    }

}
