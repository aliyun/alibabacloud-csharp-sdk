// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cloud_siem20241212.Models
{
    public class CreateDataSetRecordRequest : TeaModel {
        /// <summary>
        /// <para>The optional request token. The operation checks for duplicate records based on the primary key of the dataset.</para>
        /// 
        /// <b>Example:</b>
        /// <para>tf-t0-3-create-record</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The ID of the dataset to which the record is written.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dataset-demo</para>
        /// </summary>
        [NameInMap("DataSetId")]
        [Validation(Required=false)]
        public string DataSetId { get; set; }

        /// <summary>
        /// <para>The JSON object string, which must contain the primary key field of the dataset and its value.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;key&quot;:&quot;tf-t0-3-record&quot;,&quot;value&quot;:&quot;demo&quot;}</para>
        /// </summary>
        [NameInMap("DataSetRecordValues")]
        [Validation(Required=false)]
        public string DataSetRecordValues { get; set; }

        /// <summary>
        /// <para>The language type. Valid values: zh (Chinese) and en (English).</para>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

    }

}
