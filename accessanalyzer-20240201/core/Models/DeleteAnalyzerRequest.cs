// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AccessAnalyzer20240201.Models
{
    public class DeleteAnalyzerRequest : TeaModel {
        /// <summary>
        /// <para>The analyzer name.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>testAnalyzer</para>
        /// </summary>
        [NameInMap("AnalyzerName")]
        [Validation(Required=false)]
        public string AnalyzerName { get; set; }

    }

}
