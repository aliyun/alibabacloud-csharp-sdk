// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class GetTemplateRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to return the media assets associated with the template. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>1: Returns the associated media assets.</description></item>
        /// <item><description>0: Does not return the associated media assets.
        /// Default value: 0. This parameter is valid only for standard templates.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("RelatedMediaidFlag")]
        [Validation(Required=false)]
        public string RelatedMediaidFlag { get; set; }

        /// <summary>
        /// <para>The template ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para><b><b>20b48fb04483915d4f2cd8ac</b></b></para>
        /// </summary>
        [NameInMap("TemplateId")]
        [Validation(Required=false)]
        public string TemplateId { get; set; }

    }

}
