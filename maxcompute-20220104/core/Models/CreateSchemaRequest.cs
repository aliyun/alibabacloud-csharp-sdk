// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class CreateSchemaRequest : TeaModel {
        /// <summary>
        /// <para>The comment for the schema.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Used to organize sample data</para>
        /// </summary>
        [NameInMap("comment")]
        [Validation(Required=false)]
        public string Comment { get; set; }

    }

}
