// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Pai_dlc20201203.Models
{
    public class UpdateJobField : TeaModel {
        /// <summary>
        /// <para>The expected value of the UpdateJob asynchronous operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;dlcxxx-master-0&quot;]</para>
        /// </summary>
        [NameInMap("ExpectedValue")]
        [Validation(Required=false)]
        public string ExpectedValue { get; set; }

        /// <summary>
        /// <para>The field of the UpdateJob asynchronous operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>HotReplace</para>
        /// </summary>
        [NameInMap("Field")]
        [Validation(Required=false)]
        public string Field { get; set; }

        /// <summary>
        /// <para>The ID of the UpdateJob asynchronous operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>oper14xxx</para>
        /// </summary>
        [NameInMap("OperationID")]
        [Validation(Required=false)]
        public string OperationID { get; set; }

        /// <summary>
        /// <para>The error code of the UpdateJob asynchronous operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Completed</para>
        /// </summary>
        [NameInMap("ReasonCode")]
        [Validation(Required=false)]
        public string ReasonCode { get; set; }

        /// <summary>
        /// <para>The error message of the UpdateJob asynchronous operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>&quot;&quot;</para>
        /// </summary>
        [NameInMap("ReasonMessage")]
        [Validation(Required=false)]
        public string ReasonMessage { get; set; }

        /// <summary>
        /// <para>The status of the UpdateJob asynchronous operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Succeeded</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

    }

}
