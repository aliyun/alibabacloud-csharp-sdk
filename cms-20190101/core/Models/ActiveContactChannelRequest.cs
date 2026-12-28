// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20190101.Models
{
    public class ActiveContactChannelRequest : TeaModel {
        /// <summary>
        /// <para>The verification code used to activate the alert notification method.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ab12************************cd34</para>
        /// </summary>
        [NameInMap("ActiveCode")]
        [Validation(Required=false)]
        public string ActiveCode { get; set; }

        /// <summary>
        /// <para>The site identifier included in the activation link. <c>OFFICIAL</c> indicates the Chinese site, <c>SIN</c> indicates the Singapore site, and <c>JP</c> indicates the Japan site.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OFFICIAL</para>
        /// </summary>
        [NameInMap("Channel")]
        [Validation(Required=false)]
        public string Channel { get; set; }

        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

    }

}
