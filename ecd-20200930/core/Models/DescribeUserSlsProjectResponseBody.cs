// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ecd20200930.Models
{
    public class DescribeUserSlsProjectResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of Simple Log Service (SLS) project names that match the specified conditions.</para>
        /// </summary>
        [NameInMap("ProjectName")]
        [Validation(Required=false)]
        public List<string> ProjectName { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A87DBB05-653A-5E4B-B72B-5F4A1E07****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
