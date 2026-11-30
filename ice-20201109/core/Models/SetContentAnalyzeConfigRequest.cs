// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class SetContentAnalyzeConfigRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to automatically initiate intelligent content analysis after media asset registration is complete.</para>
        /// <para>Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Enabled.</description></item>
        /// <item><description>false: Disabled. Default value: false.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Auto")]
        [Validation(Required=false)]
        public bool? Auto { get; set; }

        /// <summary>
        /// <para>The type of library to which analysis results are saved. This parameter can be configured only when Auto is set to true. Default value: empty.</para>
        /// <list type="bullet">
        /// <item><description>TEXT: label</description></item>
        /// <item><description>FACE: face</description></item>
        /// <item><description>DNA: similar image</description></item>
        /// </list>
        /// <para>Multiple values are supported. Separate multiple values with commas (,). If this field is empty, the results of intelligent content analysis are not saved to any search library by default, and no content search of any form can be performed subsequently.</para>
        /// 
        /// <b>Example:</b>
        /// <para>TEXT,FACE</para>
        /// </summary>
        [NameInMap("SaveType")]
        [Validation(Required=false)]
        public string SaveType { get; set; }

        /// <summary>
        /// <para>The ID of the intelligent content analysis template. Each template includes the following AI analysis features:</para>
        /// <list type="bullet">
        /// <item><description>S00000101-100040: optical character recognition (OCR)</description></item>
        /// <item><description>S00000101-100060: video classification + face recognition</description></item>
        /// <item><description>S00000101-100070: OCR + video classification + face recognition</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>S00000101-100070</para>
        /// </summary>
        [NameInMap("TemplateId")]
        [Validation(Required=false)]
        public string TemplateId { get; set; }

    }

}
