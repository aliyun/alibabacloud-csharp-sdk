// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AccessAnalyzer20240201.Models
{
    public class GetFindingRequest : TeaModel {
        /// <summary>
        /// <para>The name of the analyzer to which the finding belongs.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>analyzer-example</para>
        /// </summary>
        [NameInMap("AnalyzerName")]
        [Validation(Required=false)]
        public string AnalyzerName { get; set; }

        /// <summary>
        /// <para>The ID of the finding.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>da167948-446e-4df8-b8cb-159a3930f148</para>
        /// </summary>
        [NameInMap("FindingId")]
        [Validation(Required=false)]
        public string FindingId { get; set; }

    }

}
