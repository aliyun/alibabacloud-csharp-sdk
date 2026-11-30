// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ververica20220718.Models
{
    public class UpdateUdfArtifactResult : TeaModel {
        /// <summary>
        /// <para>The colliding classes.</para>
        /// </summary>
        [NameInMap("collidingClasses")]
        [Validation(Required=false)]
        public List<UdfClass> CollidingClasses { get; set; }

        /// <summary>
        /// <para>The update message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The UDF resource is updated successfully.</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The missing classes.</para>
        /// </summary>
        [NameInMap("missingClasses")]
        [Validation(Required=false)]
        public List<UdfClass> MissingClasses { get; set; }

        /// <summary>
        /// <para>The updated UDF artifact.</para>
        /// </summary>
        [NameInMap("udfArtifact")]
        [Validation(Required=false)]
        public UdfArtifact UdfArtifact { get; set; }

        /// <summary>
        /// <para>Indicates whether the update was successful.</para>
        /// </summary>
        [NameInMap("updateSuccess")]
        [Validation(Required=false)]
        public bool? UpdateSuccess { get; set; }

    }

}
