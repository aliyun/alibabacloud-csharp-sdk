// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class GetFunctionInfoRequest : TeaModel {
        /// <summary>
        /// <para>The name of the target schema.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example_schema</para>
        /// </summary>
        [NameInMap("schemaName")]
        [Validation(Required=false)]
        public string SchemaName { get; set; }

    }

}
