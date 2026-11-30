// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class ListAllPublicMediaTagsRequest : TeaModel {
        /// <summary>
        /// <para>The media asset business type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>&quot;sticker&quot;</para>
        /// </summary>
        [NameInMap("BusinessType")]
        [Validation(Required=false)]
        public string BusinessType { get; set; }

        /// <summary>
        /// <para>The entity ID, used to distinguish different types of public copyright media assets. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Copyright_Music: public copyright music.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Copyright_Music</para>
        /// </summary>
        [NameInMap("EntityId")]
        [Validation(Required=false)]
        public string EntityId { get; set; }

    }

}
