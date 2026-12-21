// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Wyota20210420.Models
{
    public class ModifyP2pDesktopEgressModeRequest : TeaModel {
        /// <summary>
        /// <para>The instance ID of the cloud desktop.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ecd-7gghnwdsgst8ysg1m</para>
        /// </summary>
        [NameInMap("DesktopId")]
        [Validation(Required=false)]
        public string DesktopId { get; set; }

        /// <summary>
        /// <para>The egress mode for a single P2P desktop. Valid values: DIRECT (direct cloud egress) and BACKFLOW (user backflow).</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>DIRECT</para>
        /// </summary>
        [NameInMap("EgressMode")]
        [Validation(Required=false)]
        public string EgressMode { get; set; }

        /// <summary>
        /// <para>The region ID of the cloud desktop, such as cn-hangzhou.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

    }

}
