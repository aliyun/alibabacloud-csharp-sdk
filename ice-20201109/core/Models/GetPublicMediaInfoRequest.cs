// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class GetPublicMediaInfoRequest : TeaModel {
        /// <summary>
        /// <para>The IMS media asset ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>icepublic-<b><b>14e501538aeef0a3140176f6</b></b></para>
        /// </summary>
        [NameInMap("MediaId")]
        [Validation(Required=false)]
        public string MediaId { get; set; }

    }

}
