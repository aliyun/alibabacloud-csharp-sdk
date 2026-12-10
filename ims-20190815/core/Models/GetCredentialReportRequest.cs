// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ims20190815.Models
{
    public class GetCredentialReportRequest : TeaModel {
        /// <summary>
        /// <para>The maximum number of items to return. When the response is truncated because the maximum number of items is reached, the IsTruncated parameter is set to true.</para>
        /// <para>Valid values: 1 to 3501. Default value: 3501.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1000</para>
        /// </summary>
        [NameInMap("MaxItems")]
        [Validation(Required=false)]
        public string MaxItems { get; set; }

        /// <summary>
        /// <para>The token used to retrieve the next set of results when the response is truncated.</para>
        /// 
        /// <b>Example:</b>
        /// <para>EXAMPLE</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

    }

}
